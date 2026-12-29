using System;

namespace IdleSlayerModMenuCore;

public enum UpdateCheckStatus
{
    NoReleasePublished = 0,
    UpToDate = 1,
    UpdateAvailable = 2,
    InvalidCurrentVersion = 3,
    InvalidReleaseVersion = 4
}

public sealed class UpdateCheckResult
{
    internal UpdateCheckResult(
        UpdateCheckStatus status,
        string currentVersion,
        string? latestVersion,
        string? releaseUrl,
        string message)
    {
        Status = status;
        CurrentVersion = currentVersion;
        LatestVersion = latestVersion;
        ReleaseUrl = releaseUrl;
        Message = message;
    }

    public UpdateCheckStatus Status { get; }
    public string CurrentVersion { get; }
    public string? LatestVersion { get; }
    public string? ReleaseUrl { get; }
    public string Message { get; }
    public bool HasUpdate => Status == UpdateCheckStatus.UpdateAvailable;
}

/// <summary>
/// Compara versões de releases. Não baixa, instala nem substitui arquivos.
/// </summary>
public sealed class ReleaseUpdateService
{
    public UpdateCheckResult Evaluate(
        string? currentVersion,
        string? latestReleaseTag,
        string? releaseUrl = null)
    {
        if (!TryNormalize(currentVersion, out var current))
        {
            return new UpdateCheckResult(
                UpdateCheckStatus.InvalidCurrentVersion,
                currentVersion ?? string.Empty,
                null,
                null,
                "A versão instalada do Mod Menu não pôde ser interpretada.");
        }

        if (latestReleaseTag == null)
        {
            return new UpdateCheckResult(
                UpdateCheckStatus.NoReleasePublished,
                current,
                null,
                null,
                "Ainda não existe uma release estável publicada para este projeto.");
        }

        if (!TryNormalize(latestReleaseTag, out var latest))
        {
            return new UpdateCheckResult(
                UpdateCheckStatus.InvalidReleaseVersion,
                current,
                null,
                null,
                "A release mais recente retornou uma tag de versão inválida.");
        }

        var comparison = Compare(current, latest);
        if (comparison < 0)
        {
            return new UpdateCheckResult(
                UpdateCheckStatus.UpdateAvailable,
                current,
                latest,
                releaseUrl,
                "Existe uma versão mais recente do Mod Menu.");
        }

        return new UpdateCheckResult(
            UpdateCheckStatus.UpToDate,
            current,
            latest,
            releaseUrl,
            comparison == 0
                ? "O Mod Menu já está na versão mais recente."
                : "A versão instalada é mais nova que a release publicada.");
    }

    private static int Compare(string left, string right)
    {
        Version.TryParse(left, out var leftVersion);
        Version.TryParse(right, out var rightVersion);
        return leftVersion!.CompareTo(rightVersion);
    }

    private static bool TryNormalize(string? value, out string normalized)
    {
        normalized = string.Empty;
        if (value == null)
            return false;

        var candidate = value.Trim();
        if (candidate.Length == 0)
            return false;

        if (candidate.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            candidate = candidate.Substring(1);

        if (!Version.TryParse(candidate, out var parsed))
            return false;

        var version = parsed!;
        if (version.Build < 0)
            return false;

        normalized = version.Revision > 0
            ? version.Major + "." + version.Minor + "." + version.Build + "." + version.Revision
            : version.Major + "." + version.Minor + "." + version.Build;

        return true;
    }
}
