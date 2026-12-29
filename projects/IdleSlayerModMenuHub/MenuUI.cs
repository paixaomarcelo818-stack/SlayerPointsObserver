using System.Threading.Tasks;
using UnityEngine;

namespace IdleSlayerModMenuHub;

public sealed class MenuUI
{
    private readonly ConfigManager _config;
    private readonly FeatureManager _features;
    private bool _visible = true;
    private Rect _window = new(24f, 40f, 340f, 700f);
    private readonly GitHubReleaseChecker _releaseChecker = new();
    private bool _updateCheckInProgress;
    private string _updateStatus = "Ainda não verificado.";
    private string? _releaseUrl;

    public MenuUI(ConfigManager config, FeatureManager features)
    {
        _config = config;
        _features = features;
    }

    public void Draw()
    {
        if (!_visible)
        {
            if (GUI.Button(new Rect(12f, 12f, 110f, 34f), "ABRIR MENU"))
                _visible = true;
            return;
        }

        _window = GUI.Window(741203, _window, DrawWindow, "IDLE SLAYER • MOD MENU");
    }

    private async Task CheckForUpdateAsync()
    {
        _updateCheckInProgress = true;
        _updateStatus = "Consultando releases estáveis do GitHub...";
        _releaseUrl = null;

        try
        {
            var result = await _releaseChecker.CheckAsync();
            _updateStatus = result.Message +
                (result.LatestVersion == null ? string.Empty : " Última release: " + result.LatestVersion + ".");
            _releaseUrl = result.ReleaseUrl;
        }
        catch
        {
            _updateStatus = "Não foi possível consultar o GitHub. Verifique a conexão e tente novamente.";
        }
        finally
        {
            _updateCheckInProgress = false;
        }
    }

    private void DrawWindow(int id)
    {
        GUILayout.BeginVertical();

        GUILayout.Label("PROTÓTIPO DE INTERFACE");
        GUILayout.Label("Os multiplicadores ainda não alteram os ganhos do jogo.");

        var compatibility = _config.GetGameVersionCompatibility();
        GUILayout.Space(8f);
        GUILayout.Label("COMPATIBILIDADE DO JOGO");
        GUILayout.Label("Versão: " + (compatibility.NormalizedVersion ?? "não detectada"));
        GUILayout.Label("Status: " + compatibility.StatusLabel);
        GUILayout.Label(compatibility.Message);

        GUILayout.Space(8f);
        GUILayout.Label("ATUALIZAÇÃO DO MOD MENU");
        GUILayout.Label("Versão instalada: " + GitHubReleaseChecker.CurrentModMenuVersion);
        GUILayout.Label(_updateStatus);
        if (GUILayout.Button(_updateCheckInProgress ? "VERIFICANDO..." : "VERIFICAR ATUALIZAÇÃO", GUILayout.Height(30f)) &&
            !_updateCheckInProgress)
            _ = CheckForUpdateAsync();

        if (!string.IsNullOrWhiteSpace(_releaseUrl) &&
            GUILayout.Button("ABRIR PÁGINA DA RELEASE", GUILayout.Height(28f)))
            Application.OpenURL(_releaseUrl);

        GUILayout.Space(8f);
        GUILayout.Label("MOEDAS");
        var coinsEnabled = GUILayout.Toggle(
            _config.EnableCoinMultiplier.Value, "Ativar multiplicador (pendente)");
        if (coinsEnabled != _config.EnableCoinMultiplier.Value)
            _features.SetCoinMultiplier(coinsEnabled);

        GUILayout.Label($"Valor: {_config.CoinMultiplier.Value:F0}x");
        var coinValue = GUILayout.HorizontalSlider(_config.CoinMultiplier.Value, 2f, 200f);
        if (Math.Abs(coinValue - _config.CoinMultiplier.Value) > 0.1f)
            _features.SetCoinValue(coinValue);

        GUILayout.Space(10f);
        GUILayout.Label("SLAYER POINTS");
        var pointsEnabled = GUILayout.Toggle(
            _config.EnableSlayerPointsMultiplier.Value, "Ativar multiplicador (pendente)");
        if (pointsEnabled != _config.EnableSlayerPointsMultiplier.Value)
            _features.SetSlayerPointsMultiplier(pointsEnabled);

        GUILayout.Label($"Valor: {_config.SlayerPointsMultiplier.Value:F0}x");
        var pointsValue = GUILayout.HorizontalSlider(
            _config.SlayerPointsMultiplier.Value, 2f, 200f);
        if (Math.Abs(pointsValue - _config.SlayerPointsMultiplier.Value) > 0.1f)
            _features.SetSlayerPointsValue(pointsValue);

        GUILayout.Space(10f);
        GUILayout.Label("STATUS");
        GUILayout.Label(_features.GetStatusSummary());

        GUILayout.Space(8f);
        GUILayout.Label("DIAGNÓSTICO");
        var diagnosticsEnabled = GUILayout.Toggle(
            _config.EnableDiagnostics.Value, "Registrar mensagens no log");
        if (diagnosticsEnabled != _config.EnableDiagnostics.Value)
            _features.SetDiagnosticsEnabled(diagnosticsEnabled);

        GUILayout.Space(8f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("SALVAR", GUILayout.Height(32f)))
            _config.Save();
        if (GUILayout.Button("DESATIVAR MULTIPLICADORES", GUILayout.Height(32f)))
            _features.DisableAll();
        GUILayout.EndHorizontal();

        if (GUILayout.Button("MINIMIZAR", GUILayout.Height(30f)))
            _visible = false;

        GUILayout.EndVertical();
        GUI.DragWindow(new Rect(0f, 0f, 10000f, 28f));
    }
}
