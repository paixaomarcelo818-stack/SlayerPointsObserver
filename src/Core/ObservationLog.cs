using System;
using System.Collections.Generic;

namespace SlayerPoints.Core
{
    public sealed class ObservationLog
    {
        private readonly Queue<string> _entries = new Queue<string>();
        private readonly object _sync = new object();
        private readonly int _capacity;

        public ObservationLog(int capacity = 100)
        {
            _capacity = Math.Max(1, capacity);
        }

        public int Count
        {
            get
            {
                lock (_sync) return _entries.Count;
            }
        }

        public void Add(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            lock (_sync)
            {
                while (_entries.Count >= _capacity)
                    _entries.Dequeue();

                _entries.Enqueue(message);
            }
        }

        public string Dump()
        {
            lock (_sync)
                return string.Join(Environment.NewLine, _entries);
        }
    }
}
