using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AsyncBookFinder.Models;

namespace AsyncBookFinder.Services
{
    public sealed class ScoreService
    {
        public event EventHandler<int>? ProgressChanged;
        public event EventHandler? Completed;
        Thread? _worker;

        public void Start(IList<Book> books)
        {
            if (_worker != null && _worker.IsAlive) return;

            _worker = new Thread(() =>
            {
                try
                {
                    int total = books.Count, done = 0;
                    Parallel.ForEach(books, b =>
                    {
                        double s = 0;
                        if (b.CoverImage != null || b.CoverLarge != null) s += 0.5;
                        if (b.Year.HasValue)
                        {
                            var d = Math.Max(0, 2025 - b.Year.Value);
                            s += Math.Max(0, 0.5 - d / 200.0);
                        }
                        b.Score = Math.Round(s, 3);
                        var p = Interlocked.Increment(ref done) * 100 / Math.Max(1, total);
                        ProgressChanged?.Invoke(this, p);
                    });
                }
                finally { Completed?.Invoke(this, EventArgs.Empty); }
            })
            { IsBackground = true };
            _worker.Start();
        }
    }
}