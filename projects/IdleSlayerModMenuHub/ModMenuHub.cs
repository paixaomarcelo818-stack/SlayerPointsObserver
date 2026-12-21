using MelonLoader;

[assembly: MelonInfo(typeof(IdleSlayerModMenuHub.ModMenuHub), "IdleSlayerModMenuHub", "0.1.0", "paixaomarcelo818-stack")]
[assembly: MelonGame("Pablo Leban", "Idle Slayer")]

namespace IdleSlayerModMenuHub;

public sealed class ModMenuHub : MelonMod
{
    private ConfigManager? _config;
    private Diagnostics? _diagnostics;
    private MultiplierManager? _multipliers;
    private FeatureManager? _features;

    public override void OnInitializeMelon()
    {
        _diagnostics = new Diagnostics(LoggerInstance);
        _config = new ConfigManager("IdleSlayerModMenuHub");
        _multipliers = new MultiplierManager(_config, _diagnostics);
        _features = new FeatureManager(_config, _multipliers);

        _diagnostics.Info("Protótipo carregado. Nenhum ganho do jogo foi alterado.");
        var coinCandidates = GameIntegration.FindCandidateMethods("AddCoins");
        _diagnostics.Info($"Candidatos AddCoins encontrados: {coinCandidates.Count}");
        foreach (var candidate in coinCandidates.Take(20))
            _diagnostics.Info(candidate);

        var soulsCandidates = GameIntegration.FindCandidateMethods("AddSouls");
        _diagnostics.Info($"Candidatos AddSouls encontrados: {soulsCandidates.Count}");
        foreach (var candidate in soulsCandidates.Take(20))
            _diagnostics.Info(candidate);
    }
}
