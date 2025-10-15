using System.ComponentModel.DataAnnotations;

namespace MunicipalServicesMvc.Models
{
    public sealed class EventItem
    {
        public string Id { get; set; } = $"EVT-{Guid.NewGuid():N}".ToUpperInvariant();

        [Required, StringLength(120, MinimumLength = 4)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public EventCategory Category { get; set; }

        [Required, StringLength(800, MinimumLength = 10)]
        public string Summary { get; set; } = string.Empty;

        [Required] public DateTime StartsAt { get; set; }
        [Required] public DateTime EndsAt { get; set; }

        [Required, StringLength(120)]
        public string Venue { get; set; } = string.Empty;

        public bool IsPublished { get; set; } = true;

        
        public bool IsAnnouncement { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? BannerUrl { get; set; }
        public int Popularity { get; set; } = 0;

        public string? TagsCsv { get; set; }
        public IEnumerable<string> Tags =>
            string.IsNullOrWhiteSpace(TagsCsv)
                ? Enumerable.Empty<string>()
                : TagsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
