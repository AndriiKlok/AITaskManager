namespace AITaskManager.Core.Interfaces;

public interface IAIService
{
    Task<AIParseResult> ParseTextAsync(string text);
}

public class AIParseResult
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public string? Deadline { get; set; }
    public string? AssignedTo { get; set; }
    public string? Category { get; set; }
    public double Confidence { get; set; }
}
