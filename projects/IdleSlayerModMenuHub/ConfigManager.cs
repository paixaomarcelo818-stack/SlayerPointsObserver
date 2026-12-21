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
        CoinMultiplier = _category.CreateEntry("CoinMultiplier", 2f);
        EnableSlayerPointsMultiplier = _category.CreateEntry("EnableSlayerPointsMultiplier", false);
        SlayerPointsMultiplier = _category.CreateEntry("SlayerPointsMultiplier", 2f);
        EnableDiagnostics = _category.CreateEntry("EnableDiagnostics", true);
        ClampValues();
    }

    public void ClampValues()
    {
        CoinMultiplier.Value = Math.Clamp(CoinMultiplier.Value, 2f, 200f);
        SlayerPointsMultiplier.Value = Math.Clamp(SlayerPointsMultiplier.Value, 2f, 200f);
    }

    public void Save() => MelonPreferences.Save();
}
