using AITaskManager.Core.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace AITaskManager.Infrastructure.AI;

public class OllamaService(HttpClient httpClient, string model = "llama3.2") : IAIService
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _model = model;

	// Add a static readonly JsonSerializerOptions field to cache the instance
	private static readonly JsonSerializerOptions _jsonOptions = new()
	{
		PropertyNameCaseInsensitive = true
	};

	public async Task<AIParseResult> ParseTextAsync(string text)
    {
        try
        {
            var prompt = BuildPrompt(text);
            var request = new
            {
                model = _model,
				prompt,
                stream = false,
                format = "json"
            };

            var response = await _httpClient.PostAsJsonAsync("/api/generate", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaResponse>();
            if (result?.Response == null)
            {
                Console.WriteLine($"[OllamaService] No response from AI");
                return CreateFallbackResult(text);
            }

            Console.WriteLine($"[OllamaService] AI Response: {result.Response}");
            return ParseAIResponse(result.Response, text);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[OllamaService] Error: {ex.Message}");
            return CreateFallbackResult(text);
        }
    }

    private static string BuildPrompt(string userText)
    {
        var currentDate = DateTime.UtcNow.ToString("yyyy-MM-dd");

        return $@"Extract task information from this text and return ONLY valid JSON:

Text: ""{userText}""

Return JSON format:
{{
  ""title"": ""short task name"",
  ""description"": ""details or empty string"",
  ""priority"": ""High/Medium/Low"",
  ""deadline"": ""YYYY-MM-DD or null"",
  ""assignedTo"": ""person name or null"",
  ""category"": ""Call/Meeting/Development/Bug/Other""
}}

Rules:
- priority: High if urgent/ASAP/important/critical, Low if optional, otherwise Medium
- deadline: tomorrow = {DateTime.UtcNow.AddDays(1):yyyy-MM-dd}, next week = {DateTime.UtcNow.AddDays(7):yyyy-MM-dd}
- Current date: {currentDate}

Return ONLY the JSON, no explanations:";
    }

    private static AIParseResult ParseAIResponse(string aiResponse, string originalText)
    {
        try
        {
            var jsonStart = aiResponse.IndexOf('{');
            var jsonEnd = aiResponse.LastIndexOf('}');

            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonString = aiResponse.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var parsed = JsonSerializer.Deserialize<AIParseResult>(jsonString, _jsonOptions);

                if (parsed != null && !string.IsNullOrWhiteSpace(parsed.Title))
                {
                    parsed.Confidence = CalculateConfidence(parsed);
                    return parsed;
                }
            }

            return CreateFallbackResult(originalText);
        }
        catch
        {
            return CreateFallbackResult(originalText);
        }
    }

    private static AIParseResult CreateFallbackResult(string text)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var title = words.Length > 10 
            ? string.Join(" ", words.Take(10)) + "..." 
            : text;

        return new AIParseResult
        {
            Title = title,
            Description = string.Empty,
            Priority = "Medium",
            Deadline = null,
            AssignedTo = null,
            Category = "Other",
            Confidence = 0.3
        };
    }

    private static double CalculateConfidence(AIParseResult result)
    {
        var fieldsExtracted = 0;
        var totalFields = 6;

        if (!string.IsNullOrWhiteSpace(result.Title)) fieldsExtracted++;
        if (!string.IsNullOrWhiteSpace(result.Description)) fieldsExtracted++;
        if (!string.IsNullOrWhiteSpace(result.Priority)) fieldsExtracted++;
        if (result.Deadline != null) fieldsExtracted++;
        if (!string.IsNullOrWhiteSpace(result.AssignedTo)) fieldsExtracted++;
        if (!string.IsNullOrWhiteSpace(result.Category)) fieldsExtracted++;

        return Math.Round((double)fieldsExtracted / totalFields, 2);
    }

    private class OllamaResponse
    {
        public string? Response { get; set; }
    }
}
