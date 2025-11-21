namespace GrapheneTraceWebApplication.Models
{
    public class CsvResultViewModel
    {
        public string FileName { get; set; }

        // 8×8 downsampled matrix
        public double[,] SmallMatrix { get; set; }

        // Summary
        public double MinPressure { get; set; }
        public double MaxPressure { get; set; }
        public double AvgPressure { get; set; }
    }
}
