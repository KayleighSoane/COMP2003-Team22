using AnalysisEngine.Models;

namespace AnalysisEngine.Services
{
    internal class AiVisibilityAnalyzer
    {
        // load and deserialize json
        // calculate brand mention frequency and citation frequency
        // show which prompts and ai platforms each result came from
        // generate a couple simple recommendations tied to the findings

        private double mentionFrequency;
        private double citationFrequency;

        public double CalculateMentionFrequency(
            IReadOnlyCollection<AiResponse> responses, string clientBrand) 
        {
            ArgumentNullException.ThrowIfNull(responses);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientBrand); // checks for nulls

            if (responses.Count == 0) { return 0; }

            var responsesWithMention = responses.Count(response =>  // counts responses and identifies which contain the clients brand 
            response.BrandMentions.Any(BrandMention => 
            string.Equals(
                BrandMention, 
                clientBrand, 
                StringComparison.OrdinalIgnoreCase))); // compares brands to client brand and returns true if they match
               
            mentionFrequency = (double)responsesWithMention / responses.Count * 100; // store the number of responses with mentions for later use
            return mentionFrequency; // calculation for mention frequency
        }

        public double CalculateCitationFrequency(
            IReadOnlyCollection<AiResponse> responses, string clientDomain)
        {
            ArgumentNullException.ThrowIfNull(responses);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientDomain); // checks for nulls

            if (responses.Count == 0) { return 0; } 

            var normalizedUrl = NormalizeHost(clientDomain); // turns supplied url or domain into a variable that can be compared to normalized citation urls

            var responsesWithCitation = responses.Count(response => // checks whether the normalized citation matches the normalized client
            response.Citations.Any(citation =>
            string.Equals(
                NormalizeHost(citation.Url), // normalize the citation url to compare with normalized client domain
                normalizedUrl, // normalize the client domain to compare with normalized citation url
                StringComparison.OrdinalIgnoreCase))); // check if normalized citation url matches normalized client domain

            citationFrequency = responsesWithCitation / responses.Count * 100; // store the number of responses with citations for later use
            return citationFrequency; // calculation for citation frequency
        }

        private static string NormalizeHost(string urlOrDomain) // used to get the domain so all pages on a site are counted
        {
            var url = urlOrDomain.Contains("://", StringComparison.Ordinal) // check if the urlOrDomain contains http:// or https://
                ? urlOrDomain
                : $"https://{urlOrDomain}";

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) // Uri parsea addresses and extracts www.host.com out of https://
                { throw new ArgumentException($"Invalid URL or domain: {urlOrDomain}"); }

            var host = uri.Host.ToLowerInvariant();

            return host.StartsWith("www.", StringComparison.Ordinal) // remove www. prefix if present
                ? host[4..]
                : host;
        }


        // need to identify if any responses return mention but not citation
        public List<string> AiVisibilityRecommendations(IReadOnlyCollection<AiResponse> responses)
        {
            ArgumentNullException.ThrowIfNull(responses);

            var recommendations = new List<string>();

            if (responses.Count == 0) { 
                recommendations.Add("No AI responses were available to analyze.");
                return recommendations; 
            }

            if (mentionFrequency < 50 || citationFrequency < 50)
            {
                if (mentionFrequency < 50)
                {
                    recommendations.Add("-  Your brand is not being mentioned frequently enough in AI responses.");
                    recommendations.Add("   Improve your brand's visibility by creating high-quality content that is relevant to your target audience and optimizing it for search engines.");
                }

                if (citationFrequency < 50)
                {
                    recommendations.Add("-  Your website is not being cited frequently enough by AI systems.");
                    recommendations.Add("   Increase your website's authority by acquiring high-quality backlinks from reputable sources and ensuring your content is valuable and trustworthy.");
                }

            } else 
            {
                recommendations.Add("-  Your brand and website are being mentioned and cited frequently in AI responses.");
                recommendations.Add("   Continue to maintain your online presence and monitor your visibility to ensure it remains strong.");
            }

            if (mentionFrequency > citationFrequency)
            {
                recommendations.Add("-  Your brand is being mentioned more frequently than your website is being cited.");
                recommendations.Add("   Focus on improving your website's visibility and authority to ensure it is properly recognized by AI systems.");
            } else if (mentionFrequency < citationFrequency)
            {
                recommendations.Add("-  Your website is being cited more frequently than your brand is being mentioned.");
                recommendations.Add("   Focus on increasing your brand's visibility and recognition to ensure it is properly associated with your website.");
            }

            return recommendations;
        }
    }
}
