using System;
using System.IO;
using System.Security;
using SlayerPoints.Core;
using IdleSlayerModMenuCore;
using IdleSlayerModMenuHub;

namespace SlayerPoints.Tests
{
    public static class Program
    {
        private static int _pass;
        private static int _fail;

        private static void Test(string name, Action body)
        {
            try
            {
                body();
                _pass++;
                Console.WriteLine("PASS  " + name);
            }
            catch (Exception e)
            {
                _fail++;
                Console.WriteLine("FAIL  " + name + ": " + e.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
                throw new Exception(message);
        }

        private sealed class FailingSettingsStore : ISettingsStore
        {
            private readonly Exception _error;

            public FailingSettingsStore(Exception error) => _error = error;

            public bool TryRead(out string content)
            {
                content = string.Empty;
                throw _error;
            }

            public void Write(string content) => throw _error;
        }

        private sealed class ReflectionProbe
        {
            public static int CandidateMethod(string label, int amount) => amount;
        }

        private sealed class FixedGameVersionProvider : IGameVersionProvider
        {
            private readonly string _version;
            private readonly bool _available;

            public FixedGameVersionProvider(string version, bool available = true)
            {
                _version = version;
                _available = available;
            }

            public bool TryGetGameVersion(out string version)
            {
                version = _version;
                return _available;
            }
        }

        private sealed class MemorySettingsStore : ISettingsStore
        {
            public string Content { get; private set; } = string.Empty;
            public bool HasContent { get; private set; }

            public bool TryRead(out string content)
            {
                content = Content;
                return HasContent;
            }

            public void Write(string content)
            {
                Content = content;
                HasContent = true;
            }
        }

        public static int Main()
        {
            Test("Log começa vazio", () =>
            {
                var log = new ObservationLog();
                Assert(log.Count == 0, "Deveria começar vazio.");
            });

            Test("Log adiciona mensagem", () =>
            {
                var log = new ObservationLog();
                log.Add("Teste");
                Assert(log.Count == 1, "Contagem incorreta.");
            });

            Test("Log ignora mensagem vazia", () =>
            {
                var log = new ObservationLog();
                log.Add("");
                Assert(log.Count == 0, "Mensagem vazia foi adicionada.");
            });

            Test("Log respeita capacidade", () =>
            {
                var log = new ObservationLog(2);
                log.Add("A");
                log.Add("B");
                log.Add("C");
                Assert(log.Count == 2, "Capacidade não respeitada.");
                Assert(log.Dump().Contains("C"), "Última mensagem ausente.");
            });

            Test("Relatório adiciona dados", () =>
            {
                var report = new DiagnosticReport();
                report.Add("Sistema", "Android");
                Assert(report.Render().Contains("Sistema: Android"),
                    "Dado ausente.");
            });

            Test("Relatório trata valor vazio", () =>
            {
                var report = new DiagnosticReport();
                report.Add("Versão", "");
                Assert(report.Render().Contains("indisponível"),
                    "Valor vazio não foi tratado.");
            });

            Test("Relatório limita texto longo", () =>
            {
                var report = new DiagnosticReport();
                report.Add("Texto", new string('A', 500));
                Assert(report.Render().Length < 400,
                    "Texto não foi limitado.");
            });

            Test("AddSafe captura erro", () =>
            {
                var report = new DiagnosticReport();
                report.AddSafe("Teste", () =>
                    throw new InvalidOperationException());
                Assert(report.Render().Contains("indisponível"),
                    "Erro não foi tratado.");
            });

            Test("AddSafe aceita leitura normal", () =>
            {
                var report = new DiagnosticReport();
                report.AddSafe("Sistema", () => "Android");
                Assert(report.Render().Contains("Android"),
                    "Leitura não foi registrada.");
            });

            Test("Log ignora espaços", () =>
            {
                var log = new ObservationLog();
                log.Add("   ");
                Assert(log.Count == 0, "Espaços foram adicionados.");
            });

            Test("Log mantém ordem", () =>
            {
                var log = new ObservationLog();
                log.Add("Primeiro");
                log.Add("Segundo");
                var result = log.Dump();
                Assert(result.IndexOf("Primeiro") < result.IndexOf("Segundo"),
                    "Ordem incorreta.");
            });

            Test("Capacidade mínima é um", () =>
            {
                var log = new ObservationLog(0);
                log.Add("A");
                log.Add("B");
                Assert(log.Count == 1, "Capacidade mínima incorreta.");
            });

            Test("Relatório limpa quebra de linha", () =>
            {
                var report = new DiagnosticReport();
                report.Add("Teste", "Linha 1\nLinha 2");
                Assert(!report.Render().Contains("\n"),
                    "Quebra de linha não foi removida.");
            });

            Test("Relatório limpa retorno de carro", () =>
            {
                var report = new DiagnosticReport();
                report.Add("Teste", "A\rB");
                Assert(!report.Render().Contains("\r"),
                    "Retorno de carro não foi removido.");
            });

            Test("Relatório ignora chave vazia", () =>
            {
                var report = new DiagnosticReport();
                report.Add("", "Valor");
                Assert(report.Render().Length == 0,
                    "Chave vazia foi aceita.");
            });

            Test("AddSafe aceita função nula", () =>
            {
                var report = new DiagnosticReport();
                report.AddSafe("Teste", null);
                Assert(report.Render().Contains("indisponível"),
                    "Função nula não foi tratada.");
            });

            Test("Relatório aceita vários itens", () =>
            {
                var report = new DiagnosticReport();
                report.Add("A", "1");
                report.Add("B", "2");
                Assert(report.Render().Contains("A: 1") &&
                       report.Render().Contains("B: 2"),
                    "Itens ausentes.");
            });

            Test("Log respeita capacidade após várias adições", () =>
            {
                var log = new ObservationLog(3);
                log.Add("A");
                log.Add("B");
                log.Add("C");
                log.Add("D");
                Assert(log.Count == 3, "Contagem incorreta.");
                Assert(!log.Dump().Contains("A"), "Entrada antiga permaneceu.");
            });

            // MultiplierRange: regras puras do mod menu (2x a 200x).
            Test("Normalize negativo retorna mínimo", () =>
            {
                Assert(MultiplierRange.Normalize(-10f) == MultiplierRange.Minimum,
                    "Negativo deveria retornar 2x.");
            });

            Test("Normalize zero retorna mínimo", () =>
            {
                Assert(MultiplierRange.Normalize(0f) == MultiplierRange.Minimum,
                    "Zero deveria retornar 2x.");
            });

            Test("Normalize acima do máximo retorna máximo", () =>
            {
                Assert(MultiplierRange.Normalize(250f) == MultiplierRange.Maximum,
                    "Valor acima de 200 deveria retornar 200x.");
            });

            Test("Normalize NaN retorna mínimo", () =>
            {
                Assert(MultiplierRange.Normalize(float.NaN) == MultiplierRange.Minimum,
                    "NaN deveria retornar 2x.");
            });

            Test("IsValid rejeita negativo", () =>
            {
                Assert(!MultiplierRange.IsValid(-1f), "Negativo deveria ser inválido.");
            });

            Test("IsValid rejeita abaixo do mínimo", () =>
            {
                Assert(!MultiplierRange.IsValid(1.99f), "Valor abaixo de 2 deveria ser inválido.");
            });

            Test("IsValid aceita limites", () =>
            {
                Assert(MultiplierRange.IsValid(2f), "2 deveria ser válido.");
                Assert(MultiplierRange.IsValid(200f), "200 deveria ser válido.");
            });

            Test("Apply com NaN no multiplicador usa mínimo", () =>
            {
                Assert(MultiplierRange.Apply(100f, float.NaN) == 200f,
                    "Apply(100, NaN) deveria ser 100 * 2 = 200.");
            });

            Test("Apply com infinito positivo no multiplicador usa máximo", () =>
            {
                var result = MultiplierRange.Apply(100f, float.PositiveInfinity);
                Assert(result == 20000f,
                    "Apply(100, +Inf) deveria ser 100 * 200 = 20000.");
            });

            Test("Apply com base negativa retorna zero", () =>
            {
                Assert(MultiplierRange.Apply(-10f, 2f) == 0f,
                    "Base negativa deveria retornar zero.");
            });

            Test("Apply com base zero retorna zero", () =>
            {
                Assert(MultiplierRange.Apply(0f, 2f) == 0f,
                    "Base zero deveria retornar zero.");
            });


            Test("Normalize infinito positivo retorna máximo", () =>
            {
                Assert(MultiplierRange.Normalize(float.PositiveInfinity) == MultiplierRange.Maximum,
                    "+Infinity deveria retornar 200x.");
            });

            Test("Normalize infinito negativo retorna mínimo", () =>
            {
                Assert(MultiplierRange.Normalize(float.NegativeInfinity) == MultiplierRange.Minimum,
                    "-Infinity deveria retornar 2x.");
            });

            Test("Normalize preserva limites exatos", () =>
            {
                Assert(MultiplierRange.Normalize(2f) == 2f, "2x deveria permanecer 2x.");
                Assert(MultiplierRange.Normalize(200f) == 200f, "200x deveria permanecer 200x.");
            });

            Test("IsValid rejeita NaN", () =>
            {
                Assert(!MultiplierRange.IsValid(float.NaN), "NaN deveria ser inválido.");
            });

            Test("IsValid rejeita infinitos", () =>
            {
                Assert(!MultiplierRange.IsValid(float.PositiveInfinity), "+Infinity deveria ser inválido.");
                Assert(!MultiplierRange.IsValid(float.NegativeInfinity), "-Infinity deveria ser inválido.");
            });

            Test("IsValid rejeita acima do máximo", () =>
            {
                Assert(!MultiplierRange.IsValid(200.01f), "Valor acima de 200 deveria ser inválido.");
            });

            Test("Apply com base NaN retorna zero", () =>
            {
                Assert(MultiplierRange.Apply(float.NaN, 2f) == 0f,
                    "Base NaN deveria retornar zero.");
            });

            Test("Apply com base infinita retorna zero", () =>
            {
                Assert(MultiplierRange.Apply(float.PositiveInfinity, 2f) == 0f,
                    "Base infinita deveria retornar zero.");
                Assert(MultiplierRange.Apply(float.NegativeInfinity, 2f) == 0f,
                    "Base -infinita deveria retornar zero.");
            });

            Test("Apply satura overflow em float máximo", () =>
            {
                Assert(MultiplierRange.Apply(float.MaxValue, 200f) == float.MaxValue,
                    "Overflow deveria saturar em float.MaxValue.");
            });

            Test("Apply normaliza multiplicador negativo para mínimo", () =>
            {
                Assert(MultiplierRange.Apply(10f, -5f) == 20f,
                    "Multiplicador negativo deveria usar o mínimo de 2x.");
            });

            Test("Diagnostics desativado não registra mensagens", () =>
            {
                var diagnostics = new Diagnostics(
                    new MelonLoader.MelonLogger.Instance("Tests"))
                {
                    Enabled = false
                };

                diagnostics.Info("Mensagem invisível");
                diagnostics.Warn("Aviso invisível");
                Assert(diagnostics.Messages.Count == 0,
                    "O diagnóstico desativado não deveria acumular mensagens.");
            });

            Test("Diagnostics ativado registra info e warning", () =>
            {
                var diagnostics = new Diagnostics(
                    new MelonLoader.MelonLogger.Instance("Tests"));

                diagnostics.Info("Informação");
                diagnostics.Warn("Aviso");

                Assert(diagnostics.Messages.Count == 2,
                    "As duas mensagens deveriam ser registradas.");
                Assert(diagnostics.Messages[0].StartsWith("[INFO]"),
                    "A mensagem informativa deveria ter o prefixo INFO.");
                Assert(diagnostics.Messages[1].StartsWith("[WARN]"),
                    "O aviso deveria ter o prefixo WARN.");
            });

            Test("FeatureManager propaga a preferência de diagnóstico", () =>
            {
                var config = new ConfigManager("DiagnosticsTests");
                var diagnostics = new Diagnostics(
                    new MelonLoader.MelonLogger.Instance("Tests"));
                var multipliers = new MultiplierManager(config, diagnostics);
                var features = new FeatureManager(config, multipliers, diagnostics);

                features.SetDiagnosticsEnabled(false);
                Assert(!config.EnableDiagnostics.Value,
                    "A preferência de diagnóstico deveria ser desativada.");
                Assert(!diagnostics.Enabled,
                    "O logger deveria acompanhar a preferência desativada.");

                features.SetDiagnosticsEnabled(true);
                Assert(config.EnableDiagnostics.Value,
                    "A preferência de diagnóstico deveria ser ativada.");
                Assert(diagnostics.Enabled,
                    "O logger deveria acompanhar a preferência ativada.");
                Assert(diagnostics.Messages.Count == 1,
                    "A ativação deveria registrar uma mensagem de confirmação.");
            });

            Test("MultiplierManager normaliza valores configurados", () =>
            {
                var config = new ConfigManager("MultiplierTests");
                var diagnostics = new Diagnostics(
                    new MelonLoader.MelonLogger.Instance("Tests"));
                var multipliers = new MultiplierManager(config, diagnostics);

                multipliers.SetCoinValue(-10f);
                multipliers.SetSlayerPointsValue(500f);

                Assert(config.CoinMultiplier.Value == MultiplierRange.Minimum,
                    "O multiplicador de moedas deveria ser limitado a 2x.");
                Assert(config.SlayerPointsMultiplier.Value == MultiplierRange.Maximum,
                    "O multiplicador de Slayer Points deveria ser limitado a 200x.");

                multipliers.SetCoinValue(float.NaN);
                Assert(config.CoinMultiplier.Value == MultiplierRange.Minimum,
                    "NaN deveria ser normalizado para 2x.");
            });

            Test("DisableAll desativa recursos e preserva os valores", () =>
            {
                var config = new ConfigManager("DisableAllTests");
                var diagnostics = new Diagnostics(
                    new MelonLoader.MelonLogger.Instance("Tests"));
                var multipliers = new MultiplierManager(config, diagnostics);

                multipliers.SetCoinEnabled(true);
                multipliers.SetSlayerPointsEnabled(true);
                multipliers.SetCoinValue(42f);
                multipliers.SetSlayerPointsValue(75f);
                multipliers.DisableAll();

                Assert(!config.EnableCoinMultiplier.Value,
                    "O multiplicador de moedas deveria ser desativado.");
                Assert(!config.EnableSlayerPointsMultiplier.Value,
                    "O multiplicador de Slayer Points deveria ser desativado.");
                Assert(config.CoinMultiplier.Value == 42f,
                    "Desativar recursos não deveria apagar o valor de moedas.");
                Assert(config.SlayerPointsMultiplier.Value == 75f,
                    "Desativar recursos não deveria apagar o valor de Slayer Points.");
            });

            Test("FeatureManager identifica recursos ainda não aplicados", () =>
            {
                var config = new ConfigManager("StatusTests");
                var diagnostics = new Diagnostics(
                    new MelonLoader.MelonLogger.Instance("Tests"));
                var multipliers = new MultiplierManager(config, diagnostics);
                var features = new FeatureManager(config, multipliers, diagnostics);

                features.SetCoinMultiplier(true);
                features.SetSlayerPointsMultiplier(true);
                var status = features.GetStatusSummary();

                Assert(status.Contains("não aplicado"),
                    "O status de moedas deve informar que não foi aplicado.");
                Assert(status.Contains("PENDENTE DE API"),
                    "O status de Slayer Points deve informar a API pendente.");
            });

            // Contratos multiplataforma compartilhados.
            Test("Settings normaliza multiplicadores fora da faixa", () =>
            {
                var settings = new ModMenuSettings
                {
                    CoinMultiplier = -20f,
                    SlayerPointsMultiplier = 999f
                };
                settings.Normalize();
                Assert(settings.CoinMultiplier == MultiplierRange.Minimum,
                    "Moedas deveriam ser limitadas ao mínimo.");
                Assert(settings.SlayerPointsMultiplier == MultiplierRange.Maximum,
                    "Slayer Points deveriam ser limitados ao máximo.");
                Assert(settings.SchemaVersion == ModMenuSettings.CurrentSchemaVersion,
                    "Versão do esquema incorreta.");
            });

            Test("Settings normaliza NaN e infinitos", () =>
            {
                var settings = new ModMenuSettings
                {
                    CoinMultiplier = float.NaN,
                    SlayerPointsMultiplier = float.PositiveInfinity
                };
                settings.Normalize();
                Assert(settings.CoinMultiplier == MultiplierRange.Minimum,
                    "NaN deveria usar o mínimo.");
                Assert(settings.SlayerPointsMultiplier == MultiplierRange.Maximum,
                    "Infinito positivo deveria usar o máximo.");
            });

            Test("Settings Copy cria cópia independente", () =>
            {
                var original = new ModMenuSettings
                {
                    CoinMultiplierEnabled = true,
                    CoinMultiplier = 42f,
                    DiagnosticsEnabled = false
                };
                var copy = original.Copy();
                copy.CoinMultiplier = 88f;
                copy.CoinMultiplierEnabled = false;
                Assert(original.CoinMultiplier == 42f,
                    "Alterar a cópia não deveria alterar o original.");
                Assert(original.CoinMultiplierEnabled,
                    "Estado original foi alterado.");
                Assert(!copy.DiagnosticsEnabled,
                    "A cópia deveria preservar diagnóstico desativado.");
            });

            Test("Capabilities limpa texto e não presume integração verificada", () =>
            {
                var capabilities = new PlatformCapabilities(
                    PlatformTarget.AndroidArm64,
                    " Android\n ARM64 ",
                    "arm64-v8a",
                    "",
                    GameIntegrationStatus.DetectionOnly);
                Assert(capabilities.PlatformName == "Android  ARM64",
                    "Nome da plataforma não foi sanitizado.");
                Assert(capabilities.GameVersion == "Não detectada",
                    "Versão vazia deveria usar fallback.");
                Assert(!capabilities.CanModifyGame,
                    "DetectionOnly não pode declarar modificação verificada.");
            });


            // Persistência compartilhada e integração do adaptador MelonLoader.
            Test("Settings XML faz round-trip de todas as preferências", () =>
            {
                var original = new ModMenuSettings
                {
                    CoinMultiplierEnabled = true,
                    CoinMultiplier = 42.5f,
                    SlayerPointsMultiplierEnabled = true,
                    SlayerPointsMultiplier = 125f,
                    DiagnosticsEnabled = false
                };

                var xml = SettingsXmlCodec.Serialize(original);
                ModMenuSettings loaded;
                string error;
                Assert(SettingsXmlCodec.TryDeserialize(xml, out loaded, out error),
                    "A leitura do XML falhou: " + error);
                Assert(loaded.CoinMultiplierEnabled, "Toggle de moedas foi perdido.");
                Assert(loaded.CoinMultiplier == 42.5f, "Valor de moedas foi perdido.");
                Assert(loaded.SlayerPointsMultiplierEnabled, "Toggle de Slayer Points foi perdido.");
                Assert(loaded.SlayerPointsMultiplier == 125f, "Valor de Slayer Points foi perdido.");
                Assert(!loaded.DiagnosticsEnabled, "Preferência de diagnóstico foi perdida.");
            });

            Test("Settings XML preserva elementos desconhecidos", () =>
            {
                var originalXml = SettingsXmlCodec.Serialize(new ModMenuSettings());
                var extendedXml = originalXml.Replace(
                    "</IdleSlayerModMenuSettings>",
                    "<futureSetting><nested>keep-me</nested></futureSetting></IdleSlayerModMenuSettings>");

                ModMenuSettings loaded;
                string error;
                Assert(SettingsXmlCodec.TryDeserialize(extendedXml, out loaded, out error),
                    "A leitura do XML estendido falhou: " + error);
                Assert(loaded.UnknownElements.Count == 1,
                    "O elemento desconhecido não foi armazenado.");

                var copied = loaded.Copy();
                loaded.UnknownElements[0].Element("nested").Value = "changed";
                Assert(copied.UnknownElements[0].Element("nested").Value == "keep-me",
                    "Copy deveria clonar profundamente os elementos XML.");

                var roundTripped = SettingsXmlCodec.Serialize(copied);
                Assert(roundTripped.Contains("<futureSetting><nested>keep-me</nested></futureSetting>"),
                    "O elemento desconhecido não foi preservado na serialização.");
            });

            Test("Settings XML preserva atributos desconhecidos", () =>
            {
                var originalXml = SettingsXmlCodec.Serialize(new ModMenuSettings());
                var extendedXml = originalXml.Replace(
                    "<IdleSlayerModMenuSettings ",
                    "<IdleSlayerModMenuSettings futureFlag=\"keep-attribute\" ");

                ModMenuSettings loaded;
                string error;
                Assert(SettingsXmlCodec.TryDeserialize(extendedXml, out loaded, out error),
                    "A leitura do atributo desconhecido falhou: " + error);
                Assert(loaded.UnknownAttributes.Count == 1,
                    "O atributo desconhecido não foi armazenado.");

                var copied = loaded.Copy();
                loaded.UnknownAttributes[0].Value = "changed";
                Assert(copied.UnknownAttributes[0].Value == "keep-attribute",
                    "Copy deveria clonar profundamente os atributos XML.");

                var roundTripped = SettingsXmlCodec.Serialize(copied);
                Assert(roundTripped.Contains("futureFlag=\"keep-attribute\""),
                    "O atributo desconhecido não foi preservado na serialização.");
            });

            Test("Settings XML rejeita campos conhecidos duplicados", () =>
            {
                var xml = SettingsXmlCodec.Serialize(new ModMenuSettings());
                var duplicate = xml.Replace(
                    "</IdleSlayerModMenuSettings>",
                    "<coinMultiplierEnabled>false</coinMultiplierEnabled></IdleSlayerModMenuSettings>");

                ModMenuSettings loaded;
                string error;
                Assert(!SettingsXmlCodec.TryDeserialize(duplicate, out loaded, out error),
                    "Campos conhecidos duplicados deveriam ser rejeitados.");
                Assert(error.Contains("duplicados"),
                    "O motivo da rejeição deveria identificar campos duplicados.");
            });

            Test("FileSettingsStore recupera backup após interrupção", () =>
            {
                var directory = Path.Combine(Path.GetTempPath(),
                    "SlayerPointsObserverTests", Guid.NewGuid().ToString("N"));
                var path = Path.Combine(directory, "settings.xml");
                var backupPath = path + ".bak";

                try
                {
                    Directory.CreateDirectory(directory);
                    File.WriteAllText(backupPath, "conteudo-original", new System.Text.UTF8Encoding(false));

                    var store = new FileSettingsStore(path);
                    string content;
                    Assert(store.TryRead(out content), "O backup deveria ser recuperado.");
                    Assert(content == "conteudo-original", "O conteúdo recuperado está incorreto.");
                    Assert(File.Exists(path), "O arquivo original deveria ser restaurado.");
                    Assert(!File.Exists(backupPath), "O backup deveria ser consumido na recuperação.");
                }
                finally
                {
                    if (Directory.Exists(directory))
                        Directory.Delete(directory, true);
                }
            });

            Test("SettingsRepository salva e carrega pelo armazenamento", () =>
            {
                var store = new MemorySettingsStore();
                var repository = new SettingsRepository(store);
                var settings = new ModMenuSettings
                {
                    CoinMultiplierEnabled = true,
                    CoinMultiplier = 55f,
                    SlayerPointsMultiplier = 90f
                };

                repository.Save(settings);
                var loaded = repository.Load();

                Assert(store.HasContent, "O conteúdo não foi gravado.");
                Assert(loaded.CoinMultiplierEnabled, "Toggle não foi recuperado.");
                Assert(loaded.CoinMultiplier == 55f, "Multiplicador não foi recuperado.");
                Assert(loaded.SlayerPointsMultiplier == 90f, "Segundo multiplicador não foi recuperado.");
                Assert(repository.LastLoadError.Length == 0, "Não deveria existir erro de leitura.");
            });

            Test("SettingsRepository usa padrões quando o arquivo não existe", () =>
            {
                var repository = new SettingsRepository(new MemorySettingsStore());
                var loaded = repository.Load();
                Assert(loaded.CoinMultiplier == MultiplierRange.Minimum,
                    "O valor padrão de moedas deveria ser 2x.");
                Assert(loaded.SlayerPointsMultiplier == MultiplierRange.Minimum,
                    "O valor padrão de Slayer Points deveria ser 2x.");
                Assert(repository.LastLoadError.Length == 0,
                    "Arquivo ausente não é corrupção.");
            });

            Test("SettingsRepository trata falhas de segurança e armazenamento", () =>
            {
                var security = new SettingsRepository(new FailingSettingsStore(new SecurityException()));
                var unsupported = new SettingsRepository(new FailingSettingsStore(new NotSupportedException()));
                var invalidArgument = new SettingsRepository(new FailingSettingsStore(new ArgumentException()));

                Assert(security.Load().CoinMultiplier == MultiplierRange.Minimum,
                    "Falha de segurança deveria retornar padrões.");
                Assert(security.LastLoadError.Length > 0,
                    "Falha de segurança deveria ser registrada.");
                Assert(unsupported.Load().CoinMultiplier == MultiplierRange.Minimum,
                    "Armazenamento não suportado deveria retornar padrões.");
                Assert(unsupported.LastLoadError.Length > 0,
                    "Falha de suporte deveria ser registrada.");
                Assert(invalidArgument.Load().CoinMultiplier == MultiplierRange.Minimum,
                    "Argumento inválido deveria retornar padrões.");
                Assert(invalidArgument.LastLoadError.Length > 0,
                    "Argumento inválido deveria ser registrado.");
            });

            Test("SettingsRepository recupera XML corrompido com padrões", () =>
            {
                var store = new MemorySettingsStore();
                store.Write("<settings><broken>");
                var repository = new SettingsRepository(store);
                var loaded = repository.Load();
                Assert(loaded.CoinMultiplier == MultiplierRange.Minimum,
                    "A recuperação deveria usar valores padrão.");
                Assert(repository.LastLoadError.Length > 0,
                    "A corrupção deveria ser informada.");
            });

            Test("SettingsRepository rejeita versão de esquema desconhecida", () =>
            {
                var store = new MemorySettingsStore();
                store.Write("<IdleSlayerModMenuSettings schemaVersion=\"999\" />");
                var repository = new SettingsRepository(store);
                var loaded = repository.Load();
                Assert(loaded.CoinMultiplier == MultiplierRange.Minimum,
                    "Versão desconhecida deveria usar padrões.");
                Assert(repository.LastLoadError.Contains("Versão"),
                    "O motivo da recuperação deveria ser registrado.");
            });

            Test("SettingsRepository limita multiplicadores carregados", () =>
            {
                var source = new ModMenuSettings
                {
                    CoinMultiplier = 999f,
                    SlayerPointsMultiplier = float.NaN
                };
                var store = new MemorySettingsStore();
                store.Write(SettingsXmlCodec.Serialize(source));
                var loaded = new SettingsRepository(store).Load();
                Assert(loaded.CoinMultiplier == MultiplierRange.Maximum,
                    "Valor acima do máximo não foi normalizado.");
                Assert(loaded.SlayerPointsMultiplier == MultiplierRange.Minimum,
                    "NaN não foi normalizado para o mínimo.");
            });

            Test("FileSettingsStore cria diretório, grava e substitui arquivo", () =>
            {
                var directory = Path.Combine(Path.GetTempPath(),
                    "SlayerPointsObserverTests", Guid.NewGuid().ToString("N"));
                var path = Path.Combine(directory, "settings.xml");

                try
                {
                    var store = new FileSettingsStore(path);
                    store.Write("primeiro");
                    store.Write("segundo");

                    string content;
                    Assert(store.TryRead(out content), "Arquivo gravado não foi encontrado.");
                    Assert(content == "segundo", "O conteúdo não foi substituído corretamente.");
                }
                finally
                {
                    if (Directory.Exists(directory))
                        Directory.Delete(directory, true);
                }
            });

            Test("GameIntegration informa assembly e assinatura dos métodos candidatos", () =>
            {
                var matches = GameIntegration.FindCandidateMethods(nameof(ReflectionProbe.CandidateMethod));
                var found = false;

                foreach (var match in matches)
                {
                    if (match.Contains("Core.Tests", StringComparison.Ordinal) &&
                        match.Contains("ReflectionProbe::CandidateMethod", StringComparison.Ordinal) &&
                        match.Contains("System.String label", StringComparison.Ordinal) &&
                        match.Contains("System.Int32 amount", StringComparison.Ordinal) &&
                        match.Contains("System.Int32 [static]", StringComparison.Ordinal))
                    {
                        found = true;
                        break;
                    }
                }

                Assert(found, "O relatório deveria incluir assembly, parâmetros, retorno e tipo de método.");
                Assert(GameIntegration.FindCandidateMethods(" ").Count == 0,
                    "Nome vazio não deveria iniciar uma varredura reflexiva.");
            });

            // Compatibilidade de versões: somente entradas explícitas podem ser verificadas.
            Test("Versão ausente permanece não detectada", () =>
            {
                var result = new GameVersionCompatibilityService().Evaluate(null);
                Assert(result.Status == GameVersionCompatibilityStatus.NotDetected,
                    "Versão ausente não deveria ser classificada como compatível.");
                Assert(!result.CanModifyGame, "Versão ausente não pode habilitar integração.");
            });

            Test("Versão-alvo 7.4.4 é conhecida, mas não verificada", () =>
            {
                var result = new GameVersionCompatibilityService().Evaluate("7.4.4");
                Assert(result.Status == GameVersionCompatibilityStatus.KnownTargetUnverified,
                    "A versão-alvo deve continuar pendente de validação real.");
                Assert(!result.CanModifyGame,
                    "Versão-alvo não verificada não pode habilitar integração.");
                Assert(result.Message.Contains("ainda não foi verificada"),
                    "A mensagem deve explicar a ausência de validação.");
            });

            Test("Versão com prefixo v e quarto componente é normalizada", () =>
            {
                var result = new GameVersionCompatibilityService().Evaluate("v7.4.4.0");
                Assert(result.NormalizedVersion == "7.4.4",
                    "A versão equivalente deveria ser normalizada para 7.4.4.");
                Assert(result.Status == GameVersionCompatibilityStatus.KnownTargetUnverified,
                    "A normalização não deve elevar o estado de compatibilidade.");
            });

            Test("Nova versão não é aprovada automaticamente", () =>
            {
                var result = new GameVersionCompatibilityService().Evaluate("7.4.5");
                Assert(result.Status == GameVersionCompatibilityStatus.UnrecognizedVersion,
                    "Versão fora do manifesto deveria exigir validação.");
                Assert(!result.CanModifyGame,
                    "Versão não reconhecida não pode habilitar integração.");
            });

            Test("Identificador inválido não é tratado como versão compatível", () =>
            {
                var result = new GameVersionCompatibilityService().Evaluate("7.4.4-preview");
                Assert(result.Status == GameVersionCompatibilityStatus.InvalidVersion,
                    "Identificador malformado deveria ser rejeitado.");
                Assert(!result.CanModifyGame,
                    "Versão inválida não pode habilitar integração.");
            });

            Test("Somente entrada explicitamente verificada libera o estado de versão", () =>
            {
                var manifest = new GameVersionCompatibilityService(new[]
                {
                    new GameVersionCompatibilityEntry("9.0.0", GameVersionCompatibilityStatus.Verified)
                });
                var result = manifest.Evaluate("9.0.0");
                Assert(result.Status == GameVersionCompatibilityStatus.Verified,
                    "Entrada explicitamente verificada deveria ser reconhecida.");
                Assert(result.CanModifyGame,
                    "Resultado verificado deveria expor o estado de versão verificada.");
            });

            Test("CanModifyGame exige integração e versão verificadas", () =>
            {
                var targetOnly = new PlatformCapabilities(
                    PlatformTarget.WindowsX64, "Windows", "x64", "7.4.4",
                    GameIntegrationStatus.Verified,
                    GameVersionCompatibilityStatus.KnownTargetUnverified);
                var bothVerified = new PlatformCapabilities(
                    PlatformTarget.WindowsX64, "Windows", "x64", "9.0.0",
                    GameIntegrationStatus.Verified,
                    GameVersionCompatibilityStatus.Verified);

                Assert(!targetOnly.CanModifyGame,
                    "Integração não pode ser liberada com versão não verificada.");
                Assert(bothVerified.CanModifyGame,
                    "Os dois estados verificados deveriam satisfazer o contrato.");
            });

            Test("Adaptador Android declara ARM64 e mantém gameplay bloqueado", () =>
            {
                var saved = new ModMenuSettings();
                var adapter = new AndroidPlatformAdapter(
                    () => saved,
                    value => saved = value,
                    new FixedGameVersionProvider("7.4.4"));

                var capabilities = adapter.GetCapabilities();
                Assert(capabilities.Target == PlatformTarget.AndroidArm64,
                    "O alvo deveria ser Android ARM64.");
                Assert(capabilities.Architecture == "arm64-v8a",
                    "A arquitetura deveria ser arm64-v8a.");
                Assert(capabilities.CompatibilityStatus == GameVersionCompatibilityStatus.KnownTargetUnverified,
                    "7.4.4 deve permanecer não verificada.");
                Assert(capabilities.IntegrationStatus == GameIntegrationStatus.DetectionOnly,
                    "O adaptador Android não pode declarar gameplay verificado.");
                Assert(!capabilities.CanModifyGame,
                    "O adaptador Android deve falhar fechado.");
            });

            Test("Adaptador Android persiste preferências normalizadas sem ativar gameplay", () =>
            {
                var stored = new ModMenuSettings();
                var adapter = new AndroidPlatformAdapter(
                    () => stored,
                    value => stored = value,
                    new FixedGameVersionProvider("7.4.4"));

                adapter.SaveSettings(new ModMenuSettings
                {
                    CoinMultiplierEnabled = true,
                    CoinMultiplier = 999f,
                    SlayerPointsMultiplierEnabled = true,
                    SlayerPointsMultiplier = 50f
                });

                var loaded = adapter.LoadSettings();
                Assert(loaded.CoinMultiplierEnabled && loaded.CoinMultiplier == 200f,
                    "O valor de moedas deveria ser normalizado para 200x.");
                Assert(loaded.SlayerPointsMultiplierEnabled && loaded.SlayerPointsMultiplier == 50f,
                    "O valor de Slayer Points deveria ser preservado.");
                Assert(!adapter.GetCapabilities().CanModifyGame,
                    "Preferências salvas não podem habilitar integração.");
            });

            Test("Adaptador Android não detecta versão quando provedor falha", () =>
            {
                var adapter = new AndroidPlatformAdapter(
                    () => new ModMenuSettings(),
                    _ => { },
                    new FixedGameVersionProvider("7.4.4", false));

                var capabilities = adapter.GetCapabilities();
                Assert(capabilities.CompatibilityStatus == GameVersionCompatibilityStatus.NotDetected,
                    "Falha do provedor deve resultar em versão não detectada.");
                Assert(!capabilities.CanModifyGame,
                    "Falha de detecção deve manter gameplay bloqueado.");
            });

            Test("ConfigManager consulta provedor e mantém 7.4.4 em estado não verificado", () =>
            {
                var config = new ConfigManager(
                    "VersionProviderTests",
                    new FixedGameVersionProvider("7.4.4"));
                var capabilities = config.GetCapabilities();
                var compatibility = config.GetGameVersionCompatibility();

                Assert(capabilities.GameVersion == "7.4.4",
                    "A versão fornecida deveria aparecer nas capacidades.");
                Assert(capabilities.CompatibilityStatus == GameVersionCompatibilityStatus.KnownTargetUnverified,
                    "O Hub não deve presumir que a versão-alvo está validada.");
                Assert(!capabilities.CanModifyGame,
                    "O Hub deve manter a integração desativada.");
                Assert(compatibility.Status == GameVersionCompatibilityStatus.KnownTargetUnverified,
                    "O resultado do serviço deveria ser consistente.");
            });

            Test("ConfigManager implementa o contrato de adaptador sem verificar gameplay", () =>
            {
                var config = new ConfigManager("PlatformAdapterTests");
                var capabilities = config.GetCapabilities();
                Assert(capabilities.IntegrationStatus == GameIntegrationStatus.DetectionOnly,
                    "O adaptador não deve presumir integração verificada.");
                Assert(!capabilities.CanModifyGame,
                    "O adaptador não deve declarar que altera o jogo.");

                config.SaveSettings(new ModMenuSettings
                {
                    CoinMultiplierEnabled = true,
                    CoinMultiplier = 70f,
                    SlayerPointsMultiplierEnabled = true,
                    SlayerPointsMultiplier = 180f,
                    DiagnosticsEnabled = false
                });

                var loaded = config.LoadSettings();
                Assert(loaded.CoinMultiplierEnabled && loaded.CoinMultiplier == 70f,
                    "Preferências de moedas não foram conectadas.");
                Assert(loaded.SlayerPointsMultiplierEnabled && loaded.SlayerPointsMultiplier == 180f,
                    "Preferências de Slayer Points não foram conectadas.");
                Assert(!loaded.DiagnosticsEnabled,
                    "Preferência de diagnóstico não foi conectada.");
            });

            Test("Sem release publicada não oferece atualização", () =>
            {
                var result = new ReleaseUpdateService().Evaluate("0.2.0", null);
                Assert(result.Status == UpdateCheckStatus.NoReleasePublished,
                    "Projeto sem release deve informar ausência de release.");
                Assert(!result.HasUpdate,
                    "Ausência de release não deve ser confundida com atualização.");
            });

            Test("Release mais nova é identificada sem instalar arquivos", () =>
            {
                var result = new ReleaseUpdateService().Evaluate(
                    "0.2.0", "v0.3.0", "https://github.com/example/release");
                Assert(result.Status == UpdateCheckStatus.UpdateAvailable,
                    "Versão publicada mais nova deveria ser identificada.");
                Assert(result.HasUpdate,
                    "Resultado deveria indicar atualização disponível.");
                Assert(result.LatestVersion == "0.3.0",
                    "Tag com prefixo v deveria ser normalizada.");
                Assert(result.ReleaseUrl == "https://github.com/example/release",
                    "Link da release deveria ser preservado.");
            });

            Test("Mesma versão publicada é considerada atualizada", () =>
            {
                var result = new ReleaseUpdateService().Evaluate("0.3.0", "0.3.0");
                Assert(result.Status == UpdateCheckStatus.UpToDate,
                    "Versões iguais deveriam indicar que está atualizado.");
            });

            Test("Release mais antiga não provoca downgrade", () =>
            {
                var result = new ReleaseUpdateService().Evaluate("0.4.0", "0.3.9");
                Assert(result.Status == UpdateCheckStatus.UpToDate,
                    "Uma release antiga não deve ser oferecida como atualização.");
                Assert(!result.HasUpdate,
                    "Não deve sugerir downgrade.");
            });

            Test("Tag inválida de release é rejeitada", () =>
            {
                var result = new ReleaseUpdateService().Evaluate("0.2.0", "latest");
                Assert(result.Status == UpdateCheckStatus.InvalidReleaseVersion,
                    "Tag inválida deve ser rejeitada.");
                Assert(!result.HasUpdate,
                    "Tag inválida não pode gerar atualização.");
            });

            Test("Versão instalada inválida impede comparação", () =>
            {
                var result = new ReleaseUpdateService().Evaluate("dev-build", "0.3.0");
                Assert(result.Status == UpdateCheckStatus.InvalidCurrentVersion,
                    "Versão local inválida deve impedir comparação.");
                Assert(!result.HasUpdate,
                    "Comparação inválida não pode sugerir atualização.");
            });

            Console.WriteLine("");
            Console.WriteLine("RESULTADO: " + _pass + " passaram; " +
                              _fail + " falharam.");

            return _fail == 0 ? 0 : 1;
        }
    }
}
