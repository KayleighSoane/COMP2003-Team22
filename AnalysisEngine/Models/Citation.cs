
// Data model representing a cited URL and its rank

namespace AnalysisEngine.Models
{
    internal class Citation
    {
        public string Url { get; set; } = string.Empty;
        public int Rank { get; set; }
    }
}
