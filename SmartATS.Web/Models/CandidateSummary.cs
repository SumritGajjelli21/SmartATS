namespace SmartATS.Web.Models;

public class CandidateSummary
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = "#4f46e5";
    public string Email { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string AppliedRole { get; set; } = string.Empty;
    public int JobId { get; set; }
    public int ExperienceYears { get; set; }
    public string Education { get; set; } = string.Empty;
    public int MatchScore { get; set; }
    public string Status { get; set; } = "In Review";
    public DateTime AppliedDate { get; set; }
    public string ResumeFileName { get; set; } = string.Empty;
    public List<string> MatchedSkills { get; set; } = new();
    public List<string> MissingSkills { get; set; } = new();
    public string ScreeningSummary { get; set; } = string.Empty;
}
