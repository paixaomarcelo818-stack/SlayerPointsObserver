using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using IdleSlayerModMenuCore;

namespace IdleSlayerModMenuHub;

/// <summary>
/// Consulta somente os metadados da última release estável do GitHub.
/// Não baixa assets nem instala atualizações.
/// </summary>
public sealed class GitHubReleaseChecker
{
    public const string CurrentModMenuVersion = "0.2.0";

    private static readonly HttpClient Client = CreateClient();
    private readonly ReleaseUpdateService _service = new();

    public async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "https://api.github.com/repos/paixaomarcelo818-stack/SlayerPointsObserver/releases/latest");

        request.Headers.UserAgent.ParseAdd("SlayerPointsObserver-ModMenu/" + CurrentModMenuVersion);
        request.Headers.Accept.ParseAdd("application/vnd.github+json");

        using var response = await Client.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            timeout.Token).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return _service.Evaluate(CurrentModMenuVersion, null);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content
            .ReadAsStreamAsync(timeout.Token)
            .ConfigureAwait(false);

        using var document = await JsonDocument.ParseAsync(
            stream,
            cancellationToken: timeout.Token).ConfigureAwait(false);

        var root = document.RootElement;
        var tag = root.TryGetProperty("tag_name", out var tagElement)
            ? tagElement.GetString()
            : null;
        var url = root.TryGetProperty("html_url", out var urlElement)
            ? urlElement.GetString()
            : null;

        return _service.Evaluate(CurrentModMenuVersion, tag, url);
    }

    private static HttpClient CreateClient()
    {
        return new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(8)
        };
    }
}
