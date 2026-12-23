using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Security;
using System.Xml;
using System.Xml.Linq;

namespace IdleSlayerModMenuCore;

/// <summary>
/// Armazenamento simples de texto. Cada plataforma pode fornecer sua própria
/// implementação sem introduzir dependências de UI ou do jogo no núcleo.
/// </summary>
public interface ISettingsStore
{
    bool TryRead(out string content);
    void Write(string content);
}

/// <summary>
/// Armazenamento em arquivo compatível com os runtimes .NET suportados pelo núcleo.
/// O caminho deve ser fornecido pelo adaptador da plataforma.
/// </summary>
public sealed class FileSettingsStore : ISettingsStore
{
    private readonly string _filePath;

    public FileSettingsStore(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("O caminho do arquivo é obrigatório.", nameof(filePath));

        _filePath = Path.GetFullPath(filePath);
    }

    public bool TryRead(out string content)
    {
        RecoverBackupIfNeeded();

        if (!File.Exists(_filePath))
        {
            content = string.Empty;
            return false;
        }

        content = File.ReadAllText(_filePath, Encoding.UTF8);
        return true;
    }

    public void Write(string content)
    {
        if (content == null)
            throw new ArgumentNullException(nameof(content));

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        // Nome exclusivo evita colisões entre gravações e resíduos de uma execução anterior.
        var temporaryPath = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var backupPath = _filePath + ".bak";

        try
        {
            File.WriteAllText(temporaryPath, content, new UTF8Encoding(false));

            if (File.Exists(_filePath))
            {
                TryDelete(backupPath);

                try
                {
                    // O backup permite recuperar o arquivo anterior se o processo for interrompido.
                    File.Replace(temporaryPath, _filePath, backupPath);
                }
                catch (PlatformNotSupportedException)
                {
                    // Fallback sem File.Replace: mover para backup antes de instalar o novo.
                    File.Move(_filePath, backupPath);
                    try
                    {
                        File.Move(temporaryPath, _filePath);
                    }
                    catch
                    {
                        // Restaura o original quando a instalação do temporário falha.
                        if (!File.Exists(_filePath) && File.Exists(backupPath))
                            File.Move(backupPath, _filePath);
                        throw;
                    }
                }

                // Se a limpeza falhar, TryRead concluirá a limpeza na próxima leitura.
                TryDelete(backupPath);
            }
            else
            {
                File.Move(temporaryPath, _filePath);
            }
        }
        finally
        {
            TryDelete(temporaryPath);
        }
    }

    private void RecoverBackupIfNeeded()
    {
        var backupPath = _filePath + ".bak";
        if (!File.Exists(backupPath))
            return;

        if (!File.Exists(_filePath))
        {
            // Recupera o original caso a execução tenha parado entre os dois movimentos do fallback.
            File.Move(backupPath, _filePath);
            return;
        }

        // O destino existe: a substituição já foi concluída; o backup é apenas resíduo.
        TryDelete(backupPath);
    }

    private static void TryDelete(string path)
    {
        if (!File.Exists(path))
            return;

        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Resíduo temporário/backup pode ser removido em uma próxima execução.
        }
        catch (UnauthorizedAccessException)
        {
            // Não ocultar o resultado da gravação por uma falha de limpeza.
        }
    }
}

/// <summary>Serialização XML versionada, sem dependência de bibliotecas externas.</summary>
public static class SettingsXmlCodec
{
    public static string Serialize(ModMenuSettings settings)
    {
        if (settings == null)
            throw new ArgumentNullException(nameof(settings));

        var normalized = settings.Copy();
        normalized.Normalize();

        var root = new XElement("IdleSlayerModMenuSettings",
            new XAttribute("schemaVersion", ModMenuSettings.CurrentSchemaVersion),
            new XElement("coinMultiplierEnabled", normalized.CoinMultiplierEnabled),
            new XElement("slayerPointsMultiplierEnabled", normalized.SlayerPointsMultiplierEnabled),
            new XElement("coinMultiplier", normalized.CoinMultiplier.ToString("R", CultureInfo.InvariantCulture)),
            new XElement("slayerPointsMultiplier", normalized.SlayerPointsMultiplier.ToString("R", CultureInfo.InvariantCulture)),
            new XElement("diagnosticsEnabled", normalized.DiagnosticsEnabled));

        if (normalized.UnknownAttributes != null)
        {
            foreach (var unknownAttribute in normalized.UnknownAttributes)
            {
                if (unknownAttribute != null &&
                    unknownAttribute.Name != "schemaVersion" &&
                    root.Attribute(unknownAttribute.Name) == null)
                    root.Add(new XAttribute(unknownAttribute));
            }
        }

        var knownNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "coinMultiplierEnabled",
            "slayerPointsMultiplierEnabled",
            "coinMultiplier",
            "slayerPointsMultiplier",
            "diagnosticsEnabled"
        };

        if (normalized.UnknownElements != null)
        {
            foreach (var unknown in normalized.UnknownElements)
            {
                if (unknown != null && !knownNames.Contains(unknown.Name.LocalName))
                    root.Add(new XElement(unknown));
            }
        }

        var document = new XDocument(root);
        return document.ToString(SaveOptions.DisableFormatting);
    }

    public static bool TryDeserialize(string xml, out ModMenuSettings settings, out string error)
    {
        settings = new ModMenuSettings();
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(xml))
        {
            error = "O conteúdo está vazio.";
            return false;
        }

        try
        {
            var document = XDocument.Parse(xml, LoadOptions.None);
            var root = document.Root;

            if (root == null || root.Name != "IdleSlayerModMenuSettings")
            {
                error = "A raiz do arquivo de configurações é inválida.";
                return false;
            }

            string? versionText = (string?)root.Attribute("schemaVersion");
            int version;
            if (!int.TryParse(versionText, NumberStyles.Integer, CultureInfo.InvariantCulture, out version) ||
                version != ModMenuSettings.CurrentSchemaVersion)
            {
                error = "Versão de esquema não suportada.";
                return false;
            }

            bool coinEnabled;
            bool pointsEnabled;
            bool diagnosticsEnabled;
            float coinMultiplier;
            float pointsMultiplier;

            if (!TryReadBoolean(root, "coinMultiplierEnabled", out coinEnabled) ||
                !TryReadBoolean(root, "slayerPointsMultiplierEnabled", out pointsEnabled) ||
                !TryReadFloat(root, "coinMultiplier", out coinMultiplier) ||
                !TryReadFloat(root, "slayerPointsMultiplier", out pointsMultiplier) ||
                !TryReadBoolean(root, "diagnosticsEnabled", out diagnosticsEnabled))
            {
                error = "Um ou mais campos de configuração estão ausentes ou inválidos.";
                return false;
            }

            var knownNames = new HashSet<string>(StringComparer.Ordinal)
            {
                "coinMultiplierEnabled",
                "slayerPointsMultiplierEnabled",
                "coinMultiplier",
                "slayerPointsMultiplier",
                "diagnosticsEnabled"
            };

            if (knownNames.Any(name => root.Elements(name).Skip(1).Any()))
            {
                error = "O XML contém campos de configuração conhecidos duplicados.";
                return false;
            }

            settings = new ModMenuSettings
            {
                SchemaVersion = version,
                CoinMultiplierEnabled = coinEnabled,
                SlayerPointsMultiplierEnabled = pointsEnabled,
                CoinMultiplier = coinMultiplier,
                SlayerPointsMultiplier = pointsMultiplier,
                DiagnosticsEnabled = diagnosticsEnabled,
                UnknownElements = root.Elements()
                    .Where(element => !knownNames.Contains(element.Name.LocalName))
                    .Select(element => new XElement(element))
                    .ToList(),
                UnknownAttributes = root.Attributes()
                    .Where(attribute => attribute.Name != "schemaVersion")
                    .Select(attribute => new XAttribute(attribute))
                    .ToList()
            };
            settings.Normalize();
            return true;
        }
        catch (XmlException)
        {
            error = "O XML de configurações está malformado.";
            return false;
        }
        catch (InvalidOperationException)
        {
            error = "A estrutura do XML de configurações é inválida.";
            return false;
        }
    }

    private static bool TryReadBoolean(XElement root, string name, out bool value)
    {
        value = false;
        var element = root.Element(name);
        return element != null && bool.TryParse(element.Value, out value);
    }

    private static bool TryReadFloat(XElement root, string name, out float value)
    {
        value = MultiplierRange.Minimum;
        var element = root.Element(name);
        return element != null &&
               float.TryParse(element.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}

/// <summary>
/// Repositório de preferências compartilhado. Arquivo ausente ou inválido
/// retorna valores padrão e registra o motivo em LastLoadError.
/// Falhas de gravação são propagadas para que a UI possa avisar o usuário.
/// </summary>
public sealed class SettingsRepository
{
    private const int MaximumContentLength = 65536;
    private readonly ISettingsStore _store;

    public SettingsRepository(ISettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public string LastLoadError { get; private set; } = string.Empty;

    public ModMenuSettings Load()
    {
        LastLoadError = string.Empty;

        try
        {
            string content;
            if (!_store.TryRead(out content))
                return new ModMenuSettings();

            if (content.Length > MaximumContentLength)
            {
                LastLoadError = "O arquivo de configurações excede o limite permitido.";
                return new ModMenuSettings();
            }

            ModMenuSettings settings;
            string error;
            if (!SettingsXmlCodec.TryDeserialize(content, out settings, out error))
            {
                LastLoadError = error;
                return new ModMenuSettings();
            }

            return settings;
        }
        catch (IOException)
        {
            LastLoadError = "Não foi possível ler o arquivo de configurações.";
            return new ModMenuSettings();
        }
        catch (UnauthorizedAccessException)
        {
            LastLoadError = "Sem permissão para ler o arquivo de configurações.";
            return new ModMenuSettings();
        }
        catch (SecurityException)
        {
            LastLoadError = "A política de segurança bloqueou a leitura das configurações.";
            return new ModMenuSettings();
        }
        catch (NotSupportedException)
        {
            LastLoadError = "O armazenamento não oferece suporte à leitura das configurações.";
            return new ModMenuSettings();
        }
        catch (ArgumentException)
        {
            LastLoadError = "O caminho ou argumento do armazenamento é inválido.";
            return new ModMenuSettings();
        }
    }

    public void Save(ModMenuSettings settings)
    {
        if (settings == null)
            throw new ArgumentNullException(nameof(settings));

        _store.Write(SettingsXmlCodec.Serialize(settings));
    }
}
