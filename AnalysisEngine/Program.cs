
// Program.cs will contain the main entry point for the application and will be responsible for initializing and running the analysis engine.
// start with starred metrics

using AnalysisEngine.Data;
using AnalysisEngine.Services;

var provider = new DummyDataProvider();
var responses = await provider.GetAiResponsesAsync();

// client domain and brand will be hard-coded for prototype.
// in full app, can be provided by user.
// user may have to specifically provide company name separately from url

var clientDomain = "boutique-retreats.co.uk";
var clientBrand = "Boutique Retreats";

AiVisibilityAnalyzer analyzer = new AiVisibilityAnalyzer();
var mentionFrequency = analyzer.CalculateMentionFrequency(responses, clientBrand);
var citationFrequency = analyzer.CalculateCitationFrequency(responses, clientDomain);
var VisibilityRecs = analyzer.AiVisibilityRecommendations(responses);

Console.WriteLine($"Analysis Engine for {clientBrand} ({clientDomain})");
Console.WriteLine("----------");
Console.WriteLine();
Console.WriteLine($"Loaded {responses.Count} AI responses.");

foreach (var response in responses)
{
    Console.WriteLine($"{response.Platform}: {response.Prompt}");
}
Console.WriteLine();
Console.WriteLine($"Brand mention frequency: {mentionFrequency:F2}%");
Console.WriteLine($"Citation frequency: {citationFrequency:F2}%");
Console.WriteLine();
Console.WriteLine($"AI Visibility Recommendations:");
foreach (var recommendation in VisibilityRecs)
    Console.WriteLine($"{recommendation}");

public class AiDiscoverability { // How easily can your content be found by AI systems?
    // analyses crawler data returned as JSON
}

public class ContentQuality { // Is the content strucutred in a way that is easily understood by AI systems?
    // analyses crawler data returned as JSON
}

public class AiVisibility { // How often is your content being surfaced by AI systems?
    // analyses AI response data returned as JSON

    // Platform coverage: How many platforms identify the user's website at least once ONLY USEFUL IF SET OF PLATFORMS IS KNOWN
    // Need to identify which platforms return the company in at least one response
    // Store total no. platforms, number of platforms that return the company, and calculate percentage

    // Average ranking: What is the average ranking of the user's website across all platforms? ONLY EFFECTIVE IF RESPONSES ARE RANKED AND NOT JUST LISTED
    // Store rank from each response and calculate average

    // *Mention Frequency: How often is the user's website mentioned across all platforms?
    // responses mentioning client's brand / total responses

    // *Citation frequency: How often is the user's website cited by AI systems?
    // responses citing client / total responses

    // * prompt-level visibility: How often is the user's website mentioned in response to specific prompts? FOCUSES ON WHICH PROMPTS RETURN BRAND INSTEAD OF THE ANSWERS CONTAINING THEM
    // tracked prompts where brand appears / all tracked prompts
}

public class CompetitiveAnalysis { // How is your website performing compared to competitors?
    // analyses AI response data returned as JSON

    // Outrank rate: How often other websites rank higher than the client's in responses containing client's url
    // Calculate number of times client url is top rank. Calculate percentage of time client url isnt top rank.

    // * Share of voice: how many prompts contain the client's url compared to number of other competitor urls. Calculate percentage of prompts that contain client url vs no. competitors.
    // Checked across all JSON responses, total number of brand mentions, total number of responses mentioning client's url. calculate percentage

    // competitor diversity: Total number of competitors identified across all JSON responses to show market saturation
    // no. brand mentions / all mentions    
}