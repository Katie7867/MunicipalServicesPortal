using System;
using System.ComponentModel.DataAnnotations;

namespace MunicipalServicesMvc.Models
{
    public enum Ward
    {
        Unknown = 0,
        Ward1,
        Ward2,
        Ward3,
        Ward4,
        Ward5,
        Ward6,
        Ward7,
        Ward8,
        Ward9,
        Ward10,
        Other
    }

    public sealed class IssueReport
    {
        [Required]
        public string Id { get; init; } = Guid.NewGuid().ToString();

        [Required, StringLength(200, MinimumLength = 3)]
        public string Location { get; set; } = string.Empty;

        //  Keeps Location string for display/storage.
        public Ward? Ward { get; set; }

        [Required]
        public IssueCategory Category { get; set; }

        [Required, StringLength(2000, MinimumLength = 10)]
        public string Description { get; set; } = string.Empty;

        // Store sanitized relative path in wwwroot/uploads, or null
        public string? MediaPath { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Simple lifecycle for the SLA/status demo
        [Required]
        public string Status { get; set; } = "Received"; // Received → Assigned → InProgress → Resolved
    }
}
