using System.Drawing;
using Newtonsoft.Json;

namespace AsyncBookFinder.Models
{
    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int? Year { get; set; }
        public string? WorkKey { get; set; }
        public int? CoverId { get; set; }

        [JsonIgnore] public Image? CoverImage { get; set; } // mini (grid)
        [JsonIgnore] public Image? CoverLarge { get; set; } // grande (detalle)
        [JsonIgnore] public double Score { get; set; }
    }
}