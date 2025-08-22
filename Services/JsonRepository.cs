using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using AsyncBookFinder.Models;
using Newtonsoft.Json;

namespace AsyncBookFinder.Services
{
    public static class JsonRepository
    {
        public static async Task<List<Book>> LoadAsync(string path)
        {
            if (!File.Exists(path)) return new List<Book>();
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, true);
            using var sr = new StreamReader(fs, Encoding.UTF8);
            var json = await sr.ReadToEndAsync().ConfigureAwait(false);
            return JsonConvert.DeserializeObject<List<Book>>(json) ?? new List<Book>();
        }

        public static async Task SaveAsync(string path, IEnumerable<Book> data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 64 * 1024, true);
            using var sw = new StreamWriter(fs, Encoding.UTF8);
            await sw.WriteAsync(json).ConfigureAwait(false);
        }
    }
}