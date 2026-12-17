using MonthlyReport.BLL.Attributes;
using System.ComponentModel.DataAnnotations;

namespace MonthlyReport.BLL.Models
{
    public class EntryCreateRequest
    {
        [Required]
        public required string Task { get; set; }

        public DateTimeOffset DateFrom { get; set; }

        [DateGreaterThan(nameof(DateFrom))]
        public DateTimeOffset DateTo { get; set; }
    }
}
