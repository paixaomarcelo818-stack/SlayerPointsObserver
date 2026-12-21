using System;
using System.Runtime.InteropServices;
using IdleSlayerModMenuCore;
using MelonLoader;

namespace IdleSlayerModMenuHub;

public sealed class ConfigManager : IPlatformAdapter
{
    private readonly MelonPreferences_Category _category;
    private readonly IGameVersionProvider? _gameVersionProvider;
    private readonly GameVersionCompatibilityService _versionCompatibility = new();

    public MelonPreferences_Entry<bool> EnableCoinMultiplier { get; }
    public MelonPreferences_Entry<float> CoinMultiplier { get; }
    public MelonPreferences_Entry<bool> EnableSlayerPointsMultiplier { get; }
    public MelonPreferences_Entry<float> SlayerPointsMultiplier { get; }
    public MelonPreferences_Entry<bool> EnableDiagnostics { get; }

    public ConfigManager(string name, IGameVersionProvider? gameVersionProvider = null)
    {
        _gameVersionProvider = gameVersionProvider;
        _category = MelonPreferences.CreateCategory(name);
        EnableCoinMultiplier = _category.CreateEntry("EnableCoinMultiplier", false);
        CoinMultiplier = _category.CreateEntry("CoinMultiplier", MultiplierRange.Minimum);
        EnableSlayerPointsMultiplier = _category.CreateEntry("EnableSlayerPointsMultiplier", false);
        SlayerPointsMultiplier = _category.CreateEntry("SlayerPointsMultiplier", MultiplierRange.Minimum);
        EnableDiagnostics = _category.CreateEntry("EnableDiagnostics", true);
        ClampValues();
    }

    public GameVersionCompatibilityResult GetGameVersionCompatibility()
    {
        if (_gameVersionProvider == null)
            return _versionCompatibility.Evaluate(null);

        try
        {
            if (!_gameVersionProvider.TryGetGameVersion(out var detectedVersion))
                return _versionCompatibility.Evaluate(null);

            return _versionCompatibility.Evaluate(detectedVersion);
        }
        catch
        {
            // Uma falha no provedor nunca deve transformar uma versão desconhecida em compatível.
            return _versionCompatibility.Evaluate(null);
        }
    }

    public PlatformCapabilities GetCapabilities()
    {
        var compatibility = GetGameVersionCompatibility();
        var target = PlatformTarget.Unknown;

        if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                target = PlatformTarget.WindowsX64;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                target = PlatformTarget.LinuxX64;
        }

        return new PlatformCapabilities(
            target,
            RuntimeInformation.OSDescription,
            RuntimeInformation.ProcessArchitecture.ToString(),
            compatibility.NormalizedVersion ?? "Não detectada",
            GameIntegrationStatus.DetectionOnly,
            compatibility.Status);
    }

    public ModMenuSettings LoadSettings()
    {
        var settings = new ModMenuSettings
        {
            CoinMultiplierEnabled = EnableCoinMultiplier.Value,
            CoinMultiplier = CoinMultiplier.Value,
            SlayerPointsMultiplierEnabled = EnableSlayerPointsMultiplier.Value,
            SlayerPointsMultiplier = SlayerPointsMultiplier.Value,
            DiagnosticsEnabled = EnableDiagnostics.Value
        };

        settings.Normalize();
        ApplySettings(settings);
        return settings.Copy();
    }

    public void SaveSettings(ModMenuSettings settings)
    {
        if (settings == null)
            throw new ArgumentNullException(nameof(settings));

        var normalized = settings.Copy();
        normalized.Normalize();
        ApplySettings(normalized);
        Save();
    }

    public void ClampValues()
    {
        CoinMultiplier.Value = MultiplierRange.Normalize(CoinMultiplier.Value);
        SlayerPointsMultiplier.Value = MultiplierRange.Normalize(SlayerPointsMultiplier.Value);
    }

    public void Save() => MelonPreferences.Save();

    private void ApplySettings(ModMenuSettings settings)
    {
        EnableCoinMultiplier.Value = settings.CoinMultiplierEnabled;
        CoinMultiplier.Value = settings.CoinMultiplier;
        EnableSlayerPointsMultiplier.Value = settings.SlayerPointsMultiplierEnabled;
        SlayerPointsMultiplier.Value = settings.SlayerPointsMultiplier;
        EnableDiagnostics.Value = settings.DiagnosticsEnabled;
    }
}
