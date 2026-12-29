using System;
using System.Collections.Generic;

namespace IdleSlayerModMenuCore;

/// <summary>Resultado da verificação da versão do jogo contra o manifesto local.</summary>
public enum GameVersionCompatibilityStatus
{
    NotDetected = 0,
    InvalidVersion = 1,
    UnrecognizedVersion = 2,
    KnownTargetUnverified = 3,
    Unsupported = 4,
    Verified = 5
}

/// <summary>Fornece a versão do jogo a partir de uma fonte específica da plataforma.</summary>
public interface IGameVersionProvider
{
    bool TryGetGameVersion(out string? version);
}

/// <summary>Uma entrada explícita do manifesto de compatibilidade.</summary>
public sealed class GameVersionCompatibilityEntry
{
    public GameVersionCompatibilityEntry(string version, GameVersionCompatibilityStatus status)
    {
        if (!GameVersionCompatibilityService.TryNormalizeVersion(version, out var normalized))
            throw new ArgumentException("A versão do jogo deve conter pelo menos major.minor.patch.", nameof(version));

        if (status != GameVersionCompatibilityStatus.KnownTargetUnverified &&
            status != GameVersionCompatibilityStatus.Unsupported &&
            status != GameVersionCompatibilityStatus.Verified)
            throw new ArgumentOutOfRangeException(nameof(status), "O manifesto exige um estado explícito de compatibilidade.");

        Version = normalized;
        Status = status;
    }

    public string Version { get; }
    public GameVersionCompatibilityStatus Status { get; }
}

/// <summary>Resultado imutável da avaliação de compatibilidade.</summary>
public sealed class GameVersionCompatibilityResult
{
    internal GameVersionCompatibilityResult(
        string? normalizedVersion,
        GameVersionCompatibilityStatus status,
        string message)
    {
        NormalizedVersion = normalizedVersion;
        Status = status;
        Message = message;
    }

    public string? NormalizedVersion { get; }
    public GameVersionCompatibilityStatus Status { get; }
    public string Message { get; }
    public bool CanModifyGame => Status == GameVersionCompatibilityStatus.Verified;

    public string StatusLabel
    {
        get
        {
            switch (Status)
            {
                case GameVersionCompatibilityStatus.NotDetected:
                    return "NÃO DETECTADA";
                case GameVersionCompatibilityStatus.InvalidVersion:
                    return "VERSÃO INVÁLIDA";
                case GameVersionCompatibilityStatus.UnrecognizedVersion:
                    return "VERSÃO DESCONHECIDA";
                case GameVersionCompatibilityStatus.KnownTargetUnverified:
                    return "ALVO NÃO VERIFICADO";
                case GameVersionCompatibilityStatus.Unsupported:
                    return "NÃO SUPORTADA";
                case GameVersionCompatibilityStatus.Verified:
                    return "VERIFICADA";
                default:
                    return "DESCONHECIDA";
            }
        }
    }
}

/// <summary>
/// Verifica versões exatas. Versões novas ou desconhecidas nunca são consideradas
/// compatíveis automaticamente; uma versão só pode ser Verified por entrada explícita.
/// </summary>
public sealed class GameVersionCompatibilityService
{
    public const string DeclaredTargetVersion = "7.4.5";

    // Android versionCode reported for this release by an independent app-version tracker.
    // This is metadata only; runtime detection still requires a platform-specific provider.
    public const int DeclaredTargetVersionCode = 896;

    private readonly Dictionary<string, GameVersionCompatibilityStatus> _manifest;

    public GameVersionCompatibilityService()
        : this(new[]
        {
            new GameVersionCompatibilityEntry(
                DeclaredTargetVersion,
                GameVersionCompatibilityStatus.KnownTargetUnverified)
        })
    {
    }

    public GameVersionCompatibilityService(IEnumerable<GameVersionCompatibilityEntry> entries)
    {
        if (entries == null)
            throw new ArgumentNullException(nameof(entries));

        _manifest = new Dictionary<string, GameVersionCompatibilityStatus>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            if (entry == null)
                throw new ArgumentException("O manifesto não pode conter entradas nulas.", nameof(entries));

            if (_manifest.ContainsKey(entry.Version))
                throw new ArgumentException("O manifesto contém uma versão duplicada: " + entry.Version, nameof(entries));

            _manifest.Add(entry.Version, entry.Status);
        }
    }

    public GameVersionCompatibilityResult Evaluate(string? detectedVersion)
    {
        if (string.IsNullOrWhiteSpace(detectedVersion))
        {
            return new GameVersionCompatibilityResult(
                null,
                GameVersionCompatibilityStatus.NotDetected,
                "A versão do jogo não foi detectada. A integração permanece desativada.");
        }

        if (!TryNormalizeVersion(detectedVersion, out var normalized))
        {
            return new GameVersionCompatibilityResult(
                null,
                GameVersionCompatibilityStatus.InvalidVersion,
                "A fonte de versão retornou um identificador inválido. A integração permanece desativada.");
        }

        if (!_manifest.TryGetValue(normalized, out var status))
        {
            return new GameVersionCompatibilityResult(
                normalized,
                GameVersionCompatibilityStatus.UnrecognizedVersion,
                "A versão " + normalized + " não está no manifesto. É necessária uma atualização e validação antes de habilitar a integração.");
        }

        var message = status switch
        {
            GameVersionCompatibilityStatus.Verified =>
                "A versão " + normalized + " foi explicitamente verificada no manifesto.",
            GameVersionCompatibilityStatus.Unsupported =>
                "A versão " + normalized + " está marcada como não suportada. A integração permanece desativada.",
            _ =>
                "A versão " + normalized + " é o alvo declarado, mas ainda não foi verificada com as assemblies e o jogo reais."
        };

        return new GameVersionCompatibilityResult(normalized, status, message);
    }

    internal static bool TryNormalizeVersion(string? value, out string normalized)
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

        var parsedVersion = parsed!;
        if (parsedVersion.Build < 0)
            return false;

        normalized = parsedVersion.Revision > 0
            ? parsedVersion.Major + "." + parsedVersion.Minor + "." + parsedVersion.Build + "." + parsedVersion.Revision
            : parsedVersion.Major + "." + parsedVersion.Minor + "." + parsedVersion.Build;

        return true;
    }
}
