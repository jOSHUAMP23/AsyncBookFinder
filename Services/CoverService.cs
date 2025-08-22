using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AsyncBookFinder.Models;

namespace AsyncBookFinder.Services
{
    public sealed class CoverService
    {
        static readonly HttpClient _http = new HttpClient();

        public async Task DownloadAndApplyAsync(IList<Book> books, int thumbW, int thumbH, int bigW, int bigH, CancellationToken ct)
        {
            var tasks = new List<Task>();
            foreach (var b in books)
            {
                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        if (b.CoverId is int id)
                        {
                            var url = $"https://covers.openlibrary.org/b/id/{id}-L.jpg";
                            using var stream = await _http.GetStreamAsync(url, ct).ConfigureAwait(false);
                            using var img = Image.FromStream(stream);
                            b.CoverImage = ResizeFit(img, thumbW, thumbH);
                            b.CoverLarge = ResizeFit(img, bigW, bigH);
                        }
                        else { b.CoverImage = null; b.CoverLarge = null; }
                    }
                    catch { b.CoverImage = null; b.CoverLarge = null; }
                }, ct));
            }
            await Task.WhenAll(tasks).ConfigureAwait(false);
        }

        static Image ResizeFit(Image src, int maxW, int maxH)
        {
            var scale = Math.Min((double)maxW / src.Width, (double)maxH / src.Height);
            scale = Math.Min(1.0, scale);
            var w = (int)Math.Round(src.Width * scale);
            var h = (int)Math.Round(src.Height * scale);

            var bmp = new Bitmap(maxW, maxH);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.White);
            var x = (maxW - w) / 2; var y = (maxH - h) / 2;
            g.DrawImage(src, new Rectangle(x, y, w, h));
            return bmp;
        }
    }
}