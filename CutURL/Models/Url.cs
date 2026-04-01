using System.ComponentModel.DataAnnotations;

namespace CutURL.Models
{
    public class Url
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "URL is required")]
        [Url(ErrorMessage = "Invalid URL format")]
        [MaxLength(2048)]
        public string LongUrl { get; set; } = string.Empty;
        public string ShortUrl { get; set; }
        public DateTime CreationDate { get; set; }
        public float Clicks { get; set; }
    }
}
