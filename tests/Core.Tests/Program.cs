using System;
using SlayerPoints.Core;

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

            Console.WriteLine("");
            Console.WriteLine("RESULTADO: " + _pass + " passaram; " +
                              _fail + " falharam.");

            return _fail == 0 ? 0 : 1;
        }
    }
}
