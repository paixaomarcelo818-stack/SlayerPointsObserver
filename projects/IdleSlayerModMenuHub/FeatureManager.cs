namespace IdleSlayerModMenuHub;

public sealed class FeatureManager
{
    private readonly ConfigManager _config;
    private readonly MultiplierManager _multipliers;
    private readonly Diagnostics _diagnostics;

    public FeatureManager(
        ConfigManager config,
        MultiplierManager multipliers,
        Diagnostics diagnostics)
    {
        _config = config;
        _multipliers = multipliers;
        _diagnostics = diagnostics;
    }

    public void SetCoinMultiplier(bool enabled) => _multipliers.SetCoinEnabled(enabled);
    public void SetSlayerPointsMultiplier(bool enabled) => _multipliers.SetSlayerPointsEnabled(enabled);
    public void SetCoinValue(float value) => _multipliers.SetCoinValue(value);
    public void SetSlayerPointsValue(float value) => _multipliers.SetSlayerPointsValue(value);
    public void DisableAll() => _multipliers.DisableAll();

    public void SetDiagnosticsEnabled(bool enabled)
    {
        _config.EnableDiagnostics.Value = enabled;
        _diagnostics.Enabled = enabled;
        _config.Save();

        if (enabled)
            _diagnostics.Info("Diagnóstico ativado.");
    }

    public string GetStatusSummary() =>
        $"Moedas: {(_config.EnableCoinMultiplier.Value ? "SELECIONADO (não aplicado)" : "INATIVO")} " +
        $"({_config.CoinMultiplier.Value:F1}x) | " +
        $"Slayer Points: {(_config.EnableSlayerPointsMultiplier.Value ? "PENDENTE DE API" : "INATIVO")} " +
        $"({_config.SlayerPointsMultiplier.Value:F1}x) | " +
        $"Diagnóstico: {(_config.EnableDiagnostics.Value ? "ATIVO" : "INATIVO")}";
}
