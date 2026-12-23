using System;
using System.Runtime.InteropServices;

namespace IdleSlayerModMenuCore;

/// <summary>
/// Adaptador de contrato para a camada Android ARM64.
/// Expõe capacidades e preferências locais, mas nunca declara integração de gameplay.
/// A camada Android concreta fornece delegates para armazenamento e detecção da versão.
/// </summary>
public sealed class AndroidPlatformAdapter : IPlatformAdapter
{
    private readonly Func<ModMenuSettings> _loadSettings;
    private readonly Action<ModMenuSettings> _saveSettings;
    private readonly IGameVersionProvider _versionProvider;
    private readonly GameVersionCompatibilityService _compatibility;

    public AndroidPlatformAdapter(
        Func<ModMenuSettings> loadSettings,
        Action<ModMenuSettings> saveSettings,
        IGameVersionProvider versionProvider,
        GameVersionCompatibilityService? compatibility = null)
    {
        _loadSettings = loadSettings ?? throw new ArgumentNullException(nameof(loadSettings));
        _saveSettings = saveSettings ?? throw new ArgumentNullException(nameof(saveSettings));
        _versionProvider = versionProvider ?? throw new ArgumentNullException(nameof(versionProvider));
        _compatibility = compatibility ?? new GameVersionCompatibilityService();
    }

    public PlatformCapabilities GetCapabilities()
    {
        string? detectedVersion = null;
        if (_versionProvider.TryGetGameVersion(out var version))
            detectedVersion = version;

        var result = _compatibility.Evaluate(detectedVersion);
        return new PlatformCapabilities(
            PlatformTarget.AndroidArm64,
            "Android",
            "arm64-v8a",
            result.NormalizedVersion ?? "Não detectada",
            GameIntegrationStatus.DetectionOnly,
            result.Status);
    }

    public ModMenuSettings LoadSettings()
    {
        var settings = _loadSettings() ?? new ModMenuSettings();
        var copy = settings.Copy();
        copy.Normalize();
        return copy;
    }

    public void SaveSettings(ModMenuSettings settings)
    {
        if (settings == null)
            throw new ArgumentNullException(nameof(settings));

        var copy = settings.Copy();
        copy.Normalize();
        _saveSettings(copy);
    }
}
