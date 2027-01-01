using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

// Data model representing one answer from one platforms for one prompt

namespace AnalysisEngine.Models
{
    internal class AiResponse
    {
        public string Platform { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Prompt { get; set; } = string.Empty;
        public DateTime RunDate { get; set; }
        public string AnswerText { get; set; } = string.Empty;

        public List<string> BrandMentions { get; set; } = new List<string>();
        public List<Citation> Citations { get; set; } = new List<Citation>();
        
    }
}
