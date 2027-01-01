using AnalysisEngine.Models;

namespace AnalysisEngine.Services
{
    internal class AiVisibilityAnalyzer
    {
        // load and deserialize json
        // calculate brand mention frequency and citation frequency
        // show which prompts and ai platforms each result came from
        // generate a couple simple recommendations tied to the findings

        public double CalculateBrandMentionVisibility(
            IReadOnlyCollection<AiResponse> responses, string clientBrand) 
        {
            ArgumentNullException.ThrowIfNull(responses);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientBrand); // checks for nulls

            if (responses.Count == 0) { return 0; }

            var responsesWithMention = responses.Count(response =>  // counts responses and identifies which contain the clients brand 
            response.BrandMentions.Any(BrandMention => 
            string.Equals(BrandMention, clientBrand, StringComparison.OrdinalIgnoreCase))); // compares brands to client brand and returns true if they match

            return (double)responsesWithMention / responses.Count * 100; // calculation for mention frequency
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

            return (double)responsesWithCitation / responses.Count * 100; // calculation for citation frequency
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
    }
}
