using System;
using SlayerPoints.Core;
using IdleSlayerModMenuCore;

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

            Console.WriteLine("");
            Console.WriteLine("RESULTADO: " + _pass + " passaram; " +
                              _fail + " falharam.");

            return _fail == 0 ? 0 : 1;
        }
    }
}
