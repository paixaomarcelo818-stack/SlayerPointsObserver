using System;
using System.Collections.Generic;

namespace SlayerPoints.Core
{
    public sealed class DiagnosticReport
    {
        private readonly List<KeyValuePair<string, string>> _items =
            new List<KeyValuePair<string, string>>();

        public void Add(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                return;

            _items.Add(new KeyValuePair<string, string>(
                Clean(key), Clean(value)));
        }

        public void AddSafe(string key, Func<string> read)
        {
            try
            {
                Add(key, read == null ? "indisponível" : read());
            }
            catch
            {
                Add(key, "indisponível");
            }
        }

        public string Render()
        {
            var lines = new List<string>();

            foreach (var item in _items)
                lines.Add(item.Key + ": " + item.Value);

            return string.Join(Environment.NewLine, lines);
        }

        private static string Clean(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "indisponível";

            value = value.Replace('\r', ' ').Replace('\n', ' ').Trim();

            return value.Length > 300 ? value.Substring(0, 300) : value;
        }
    }
}
