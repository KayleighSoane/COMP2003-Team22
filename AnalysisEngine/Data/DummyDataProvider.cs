using AnalysisEngine.Models;

// deserializes JSON into model objects

namespace AnalysisEngine.Data
{
    internal class DummyDataProvider
    {
        public List<AiResponse> GetAiResponses() 
        {
            return new List<AiResponse>(); // gets responses from json file and deserializes into objects in a list
        }

        public async Task<List<AiResponse>> GetAiResponsesAsync() // async so that it can be called from the main program without blocking the main thread
        {
            var filePath = Path.Combine( // combines the base directory of the application with the relative path to the JSON file containing AI responses
                AppContext.BaseDirectory,
                "Data",
                "ai-responses.json");

            await using var stream = File.OpenRead(filePath); // opens the JSON file for reading and returns a stream that can be used to read the contents of the file

            var options = new System.Text.Json.JsonSerializerOptions { // sets case insensitive property
                PropertyNameCaseInsensitive = true
            };

            var responses = await System.Text.Json.JsonSerializer.DeserializeAsync<List<AiResponse>>(stream, options); // deserializes json data in stream into object list. options configures deserializer to ignore case

            return responses ?? throw new InvalidDataException("The AI responses JSON file is empty or invalid.");
        }
    }
}
