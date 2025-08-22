using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AsyncBookFinder.Models;
using Newtonsoft.Json.Linq;

namespace AsyncBookFinder.Services
{
    public sealed class OpenLibraryService
    {
        static readonly HttpClient _http = new HttpClient { BaseAddress = new Uri("https://openlibrary.org/") };

        public async Task<List<Book>> SearchAsync(IEnumerable<string> queries, CancellationToken ct)
        {
            var tasks = queries.Select(q => SearchOneAsync(q.Trim(), ct)).ToArray();
            var results = await Task.WhenAll(tasks).ConfigureAwait(false);

            return results.SelectMany(x => x)
                          .GroupBy(b => (b.Title.Trim().ToLowerInvariant(), b.Author.Trim().ToLowerInvariant()))
                          .Select(g => g.OrderByDescending(b => b.CoverId.HasValue)
                                        .ThenByDescending(b => b.Year ?? 0).First())
                          .Take(4)
                          .ToList();
        }

        private async Task<List<Book>> SearchOneAsync(string query, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(query)) return new();
            var url = $"search.json?q={Uri.EscapeDataString(query)}&fields=title,author_name,first_publish_year,cover_i,key&limit=10";

            using var res = await _http.GetAsync(url, ct).ConfigureAwait(false);
            res.EnsureSuccessStatusCode();
            var json = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            var docs = (JArray?)(JObject.Parse(json)["docs"]) ?? new JArray();
            var list = new List<Book>();
            foreach (var d in docs)
            {
                var title = d["title"]?.ToString() ?? "";
                var author = (d["author_name"] as JArray)?.FirstOrDefault()?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(title)) continue;

                list.Add(new Book
                {
                    Title = title,
                    Author = author,
                    Year = d["first_publish_year"]?.ToObject<int?>(),
                    CoverId = d["cover_i"]?.ToObject<int?>(),
                    WorkKey = d["key"]?.ToString()
                });
            }
            return list;
        }
    }
}