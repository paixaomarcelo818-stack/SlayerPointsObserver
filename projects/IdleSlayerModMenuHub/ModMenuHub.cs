using MelonLoader;

[assembly: MelonInfo(typeof(IdleSlayerModMenuHub.ModMenuHub), "IdleSlayerModMenuHub", IdleSlayerModMenuHub.GitHubReleaseChecker.CurrentModMenuVersion, "paixaomarcelo818-stack")]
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
        _config = new ConfigManager("IdleSlayerModMenuHub");
        _diagnostics = new Diagnostics(LoggerInstance)
        {
            Enabled = _config.EnableDiagnostics.Value
        };

        _multipliers = new MultiplierManager(_config, _diagnostics);
        _features = new FeatureManager(_config, _multipliers, _diagnostics);
        _menu = new MenuUI(_config, _features);

        if (_diagnostics.Enabled)
        {
            var compatibility = _config.GetGameVersionCompatibility();
            _diagnostics.Info("Compatibilidade do jogo: " + compatibility.StatusLabel + " — " + compatibility.Message);
            _diagnostics.Info("Protótipo carregado. A interface está disponível; ganhos do jogo não são alterados.");
            LogCandidates("AddCoins");
            LogCandidates("AddSouls");
        }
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
