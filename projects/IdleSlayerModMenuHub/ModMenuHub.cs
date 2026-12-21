using MelonLoader;

[assembly: MelonInfo(typeof(IdleSlayerModMenuHub.ModMenuHub), "IdleSlayerModMenuHub", "0.2.0", "paixaomarcelo818-stack")]
[assembly: MelonGame("Pablo Leban", "Idle Slayer")]

namespace IdleSlayerModMenuHub;

public sealed class ModMenuHub : MelonMod
{
    private ConfigManager? _config;
    private Diagnostics? _diagnostics;
    private MultiplierManager? _multipliers;
    private FeatureManager? _features;
    private MenuUI? _menu;

    public override void OnInitializeMelon()
    {
        _diagnostics = new Diagnostics(LoggerInstance);
        _config = new ConfigManager("IdleSlayerModMenuHub");
        _multipliers = new MultiplierManager(_config, _diagnostics);
        _features = new FeatureManager(_config, _multipliers);
        _menu = new MenuUI(_config, _features);

        _diagnostics.Info("Protótipo carregado. A interface está disponível; ganhos do jogo não são alterados.");
        LogCandidates("AddCoins");
        LogCandidates("AddSouls");
    }

    public override void OnGUI()
    {
        _menu?.Draw();
    }

    public override void OnApplicationQuit()
    {
        _config?.Save();
    }

    private void LogCandidates(string methodName)
    {
        var candidates = GameIntegration.FindCandidateMethods(methodName);
        _diagnostics?.Info($"Candidatos {methodName} encontrados: {candidates.Count}");
        foreach (var candidate in candidates.Take(20))
            _diagnostics?.Info(candidate);
    }
}
