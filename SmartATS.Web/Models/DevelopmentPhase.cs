namespace SmartATS.Web.Models;

public class DevelopmentPhase
{
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Status { get; set; } = "Planned";
    public List<string> Deliverables { get; set; } = new();
    public string ExpectedOutcome { get; set; } = string.Empty;
}
