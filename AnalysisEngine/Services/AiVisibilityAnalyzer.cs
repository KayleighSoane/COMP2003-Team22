using AnalysisEngine.Models;

namespace AnalysisEngine.Services
{
    internal class AiVisibilityAnalyzer
    {
        // load and deserialize json
        // calculate brand mention frequency and citation frequency
        // show which prompts and ai platforms each result came from
        // generate a couple simple recommendations tied to the findings

        public double CalculateMentionFrequency (
            IReadOnlyCollection<AiResponse> responses, string clientBrand) 
        {
            ArgumentNullException.ThrowIfNull(responses);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientBrand); // checks for nulls

            if (responses.Count == 0) { return 0; }

            var responsesWithMention = 0;
            
            foreach (var response in responses)
            {
                var brandMentioned = false;

                foreach (var mention in response.BrandMentions)
                {
                    if (string.Equals(
                        mention,
                        clientBrand,
                        StringComparison.OrdinalIgnoreCase))
                    { 
                        brandMentioned = true;
                        break;
                    }
                }
                
                if (brandMentioned) { responsesWithMention++; } // only count each response once even if multiple mentions
            }
                
            return (double)responsesWithMention / responses.Count * 100; 
        }


        public double CalculateCitationFrequency (
            IReadOnlyCollection<AiResponse> responses, string clientDomain)
        {
            ArgumentNullException.ThrowIfNull(responses);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientDomain); // checks for nulls

            if (responses.Count == 0) { return 0; } 

            var normalizedUrl = NormalizeHost(clientDomain); // turns supplied url or domain into a variable that can be compared to normalized citation urls
            var responsesWithCitation = 0;

            foreach (var response in responses)
            {
                var brandCited = false;

                foreach (var citation in response.Citations)
                {
                    if (string.Equals(
                        NormalizeHost(citation.Url), // normalize the citation url to compare with normalized client domain
                        normalizedUrl, // 
                        StringComparison.OrdinalIgnoreCase)) 
                    {
                        brandCited = true;
                        break;
                    }
                }
                    
                if (brandCited) { responsesWithCitation++; } // only count each response once even if multiple citations
            }

            return (double)responsesWithCitation / responses.Count * 100;
        }


        private static string NormalizeHost(string urlOrDomain) // used to get the domain so all pages on a site are counted
        {
            var url = urlOrDomain.Contains("://", StringComparison.Ordinal) // check if the urlOrDomain contains http:// or https://
                ? urlOrDomain
                : $"https://{urlOrDomain}";

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) // Uri parses addresses and extracts www.host.com out of https://
                { throw new ArgumentException($"Invalid URL or domain: {urlOrDomain}"); }

            var host = uri.Host.ToLowerInvariant();

            return host.StartsWith("www.", StringComparison.Ordinal) // remove www. prefix if present
                ? host[4..]
                : host;
        }



        public double CalculatePlatformCoverage(IReadOnlyCollection<AiResponse> responses, string clientBrand, IReadOnlyCollection<string> expectedPlatforms)
        {
            ArgumentNullException.ThrowIfNull(responses);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientBrand); // checks for nulls
            ArgumentNullException.ThrowIfNull(expectedPlatforms);

            if (responses.Count == 0 || expectedPlatforms.Count == 0) { return 0; } // prevents division error if no responses or no expected platforms are provided

            var platformsMentionBrand = 0;

            foreach (var platform in expectedPlatforms)
            {
                var thisPlatformMentioned = false;

                foreach (var response in responses)
                {
                    if (string.Equals(
                            response.Platform,
                            platform,
                            StringComparison.OrdinalIgnoreCase) &&
                        response.BrandMentions.Any(mention =>
                           string.Equals(
                               mention,
                               clientBrand,
                               StringComparison.OrdinalIgnoreCase)
                           )
                        )
                    {
                        thisPlatformMentioned = true;
                        break;
                    }
                }

                if (thisPlatformMentioned) platformsMentionBrand++;

            }

            return (double)platformsMentionBrand / expectedPlatforms.Count * 100;
        }


        // need to identify if any responses return mention but not citation
        // recommendations arent very specific yet as the analysis is very basic.
        public (List<string> feedback, List<string> recommendations) AiVisibilityRecommendations(IReadOnlyCollection<AiResponse> responses, string clientBrand, string clientDomain,
            double mentionFrequency,
            double citationFrequency,
            double platformCoverage)
        {
            ArgumentNullException.ThrowIfNull(responses);
 
            List<string> recommendations = []; // direct actions to take to improve visibility
            List<string> feedback = []; // feedback based on analysis. separate to recommendations.

            if (responses.Count == 0)
            {
                recommendations.Add("No AI responses were available to analyze.");
                return (feedback, recommendations);
            }

            foreach (var response in responses)
            {
                var brandMentioned = response.BrandMentions.Any(mention => string.Equals(mention, clientBrand, StringComparison.OrdinalIgnoreCase));
                var brandCited = response.Citations.Any(citation => string.Equals(NormalizeHost(citation.Url), NormalizeHost(clientDomain), StringComparison.OrdinalIgnoreCase));
                var mentionedAndCited = brandMentioned && brandCited;

                if (brandMentioned && !brandCited)
                {
                    feedback.Add("At least one platform mentions your brand but does not cite your website.");
                    recommendations.Add("Review pages relevant to these prompts and check whether they provide clear, directly useful information to improve citation.");
                    break; // only need to add this recommendation once, no need to check all responses
                }
                if (!brandMentioned && brandCited)
                {
                    feedback.Add("At least one platform cites your website but does not mention your brand.");
                    recommendations.Add("Review pages relevant to these prompts and check whether they provide clear, directly useful information to improve brand mentions.");
                    break; // only need to add this recommendation once, no need to check all responses
                }

            }
            if (mentionFrequency == 0)
            {
                feedback.Add("Your brand is never mentioned in the AI responses to these prompts.");
                recommendations.Add("Review whether the site covers the topic behind these prompts. Consider creating or improving content that is directly relevant to these prompts to increase brand mentions.");
            }
            if (citationFrequency == 0)
            {
                feedback.Add("Your website is never cited in the AI responses to these prompts.");
                recommendations.Add("Review whether the site covers the topic behind these prompts. Consider creating or improving content that is directly relevant to these prompts to increase citations.");
            }

            if (mentionFrequency > citationFrequency)
            {
                feedback.Add("Your brand is being mentioned more frequently than your website is being cited.");
                recommendations.Add("Focus on improving your website's visibility and authority to ensure it is properly recognized by AI systems.");
            } 
            else if (mentionFrequency < citationFrequency)
            {
                feedback.Add("Your website is being cited more frequently than your brand is being mentioned.");
                recommendations.Add("Focus on increasing your brand's visibility and recognition to ensure it is properly associated with your website.");
            }

            if (platformCoverage < 50)
            { 
                recommendations.Add("Consider diversifying your content distribution and outreach strategies to increase visibility across more platforms.");
            }

            return (feedback, recommendations);
        }
    }
}
