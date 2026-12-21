using IdleSlayerModMenuCore;

namespace IdleSlayerModMenuHub;

/// <summary>
/// Coordena estados de recursos sem escrever em campos desconhecidos do jogo.
/// Os ganhos reais permanecem bloqueados até a API da versão instalada ser verificada.
/// </summary>
public sealed class MultiplierManager
{
    private readonly ConfigManager _config;
    private readonly Diagnostics _diagnostics;

    public MultiplierManager(ConfigManager config, Diagnostics diagnostics)
    {
        _config = config;
        _diagnostics = diagnostics;
    }

    public void SetCoinEnabled(bool enabled)
    {
        _config.EnableCoinMultiplier.Value = enabled;
        if (enabled)
            _diagnostics.Warn("Multiplicador de moedas selecionado, mas ainda não aplicado: método e assinatura do jogo não foram verificados.");
        _config.Save();
    }

    public void SetSlayerPointsEnabled(bool enabled)
    {
        _config.EnableSlayerPointsMultiplier.Value = enabled;
        if (enabled)
            _diagnostics.Warn("Multiplicador de Slayer Points indisponível até confirmar a API real do jogo.");
        _config.Save();
    }

    public void SetCoinValue(float value)
    {
        _config.CoinMultiplier.Value = MultiplierRange.Normalize(value);
        _config.Save();
    }

    public void SetSlayerPointsValue(float value)
    {
        _config.SlayerPointsMultiplier.Value = MultiplierRange.Normalize(value);
        _config.Save();
    }

    public void DisableAll()
    {
        _config.EnableCoinMultiplier.Value = false;
        _config.EnableSlayerPointsMultiplier.Value = false;
        _config.Save();
        _diagnostics.Info("Recursos experimentais desativados.");
    }
}
