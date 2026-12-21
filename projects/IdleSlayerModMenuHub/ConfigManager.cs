using IdleSlayerModMenuCore;
using MelonLoader;

namespace IdleSlayerModMenuHub;

public sealed class ConfigManager
{
    private readonly MelonPreferences_Category _category;

    public MelonPreferences_Entry<bool> EnableCoinMultiplier { get; }
    public MelonPreferences_Entry<float> CoinMultiplier { get; }
    public MelonPreferences_Entry<bool> EnableSlayerPointsMultiplier { get; }
    public MelonPreferences_Entry<float> SlayerPointsMultiplier { get; }
    public MelonPreferences_Entry<bool> EnableDiagnostics { get; }

    public ConfigManager(string name)
    {
        _category = MelonPreferences.CreateCategory(name);
        EnableCoinMultiplier = _category.CreateEntry("EnableCoinMultiplier", false);
        CoinMultiplier = _category.CreateEntry("CoinMultiplier", MultiplierRange.Minimum);
        EnableSlayerPointsMultiplier = _category.CreateEntry("EnableSlayerPointsMultiplier", false);
        SlayerPointsMultiplier = _category.CreateEntry("SlayerPointsMultiplier", MultiplierRange.Minimum);
        EnableDiagnostics = _category.CreateEntry("EnableDiagnostics", true);
        ClampValues();
    }

    public void ClampValues()
    {
        CoinMultiplier.Value = MultiplierRange.Normalize(CoinMultiplier.Value);
        SlayerPointsMultiplier.Value = MultiplierRange.Normalize(SlayerPointsMultiplier.Value);
    }

    public void Save() => MelonPreferences.Save();
}
