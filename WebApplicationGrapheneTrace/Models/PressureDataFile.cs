using System.ComponentModel.DataAnnotations;

namespace GrapheneTraceWebApplication.Models
{
    public class PressureDataFile
    {
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        public string Prefix { get; set; }
        public string IdentityUserId { get; set; }
        public DateTime RecordedDate { get; set; }
        public DateTime UploadedAt { get; set; }

        // summary fields
        public double MinPressure { get; set; }
        public double MaxPressure { get; set; }
        public double AvgPressure { get; set; }
    }
}
