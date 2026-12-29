using System.Collections.Generic;
using System.Xml.Linq;

namespace IdleSlayerModMenuCore;

/// <summary>Identifica o ambiente em que um adaptador está executando.</summary>
public enum PlatformTarget
{
    Unknown = 0,
    WindowsX64 = 1,
    LinuxX64 = 2,
    AndroidArm64 = 3
}

/// <summary>Estado de integração com o jogo. Não confundir com build bem-sucedido.</summary>
public enum GameIntegrationStatus
{
    Unavailable = 0,
    DetectionOnly = 1,
    ReadyForValidation = 2,
    Verified = 3
}

/// <summary>Capacidades declaradas pelo adaptador da plataforma.</summary>
public sealed class PlatformCapabilities
{
    public PlatformCapabilities(
        PlatformTarget target,
        string platformName,
        string architecture,
        string gameVersion,
        GameIntegrationStatus integrationStatus,
        GameVersionCompatibilityStatus compatibilityStatus = GameVersionCompatibilityStatus.NotDetected)
    {
        Target = target;
        PlatformName = Clean(platformName, "Desconhecida");
        Architecture = Clean(architecture, "Desconhecida");
        GameVersion = Clean(gameVersion, "Não detectada");
        IntegrationStatus = integrationStatus;
        CompatibilityStatus = compatibilityStatus;
    }

    public PlatformTarget Target { get; }
    public string PlatformName { get; }
    public string Architecture { get; }
    public string GameVersion { get; }
    public GameIntegrationStatus IntegrationStatus { get; }
    public GameVersionCompatibilityStatus CompatibilityStatus { get; }

    public bool CanModifyGame =>
        IntegrationStatus == GameIntegrationStatus.Verified &&
        CompatibilityStatus == GameVersionCompatibilityStatus.Verified;

    private static string Clean(string? value, string fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
            return fallback;

        return value!.Replace("\r", " ").Replace("\n", " ").Trim();
    }
}

/// <summary>Preferências portáveis; não afirmam que os recursos alteram o jogo.</summary>
public sealed class ModMenuSettings
{
    public const int CurrentSchemaVersion = 1;

    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    public bool CoinMultiplierEnabled { get; set; }
    public bool SlayerPointsMultiplierEnabled { get; set; }
    public float CoinMultiplier { get; set; } = MultiplierRange.Minimum;
    public float SlayerPointsMultiplier { get; set; } = MultiplierRange.Minimum;
    public bool DiagnosticsEnabled { get; set; } = true;
    public List<XElement> UnknownElements { get; set; } = new List<XElement>();
    public List<XAttribute> UnknownAttributes { get; set; } = new List<XAttribute>();

    public void Normalize()
    {
        SchemaVersion = CurrentSchemaVersion;
        CoinMultiplier = MultiplierRange.Normalize(CoinMultiplier);
        SlayerPointsMultiplier = MultiplierRange.Normalize(SlayerPointsMultiplier);
    }

    public ModMenuSettings Copy()
    {
        return new ModMenuSettings
        {
            SchemaVersion = SchemaVersion,
            CoinMultiplierEnabled = CoinMultiplierEnabled,
            SlayerPointsMultiplierEnabled = SlayerPointsMultiplierEnabled,
            CoinMultiplier = CoinMultiplier,
            SlayerPointsMultiplier = SlayerPointsMultiplier,
            DiagnosticsEnabled = DiagnosticsEnabled,
            UnknownElements = UnknownElements == null
                ? new List<XElement>()
                : UnknownElements.ConvertAll(element => new XElement(element)),
            UnknownAttributes = UnknownAttributes == null
                ? new List<XAttribute>()
                : UnknownAttributes.ConvertAll(attribute => new XAttribute(attribute))
        };
    }
}

/// <summary>
/// Contrato mínimo para adaptadores de UI/armazenamento de cada plataforma.
/// A implementação não deve declarar integração de gameplay como verificada
/// sem testes contra a versão real do jogo.
/// </summary>
public interface IPlatformAdapter
{
    PlatformCapabilities GetCapabilities();
    ModMenuSettings LoadSettings();
    void SaveSettings(ModMenuSettings settings);
}
