namespace SmartATS.Web.Models;

public class JobSummary
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string WorkMode { get; set; } = "Hybrid";
    public string EmploymentType { get; set; } = "Full-Time";
    public string ExperienceLevel { get; set; } = string.Empty;
    public string SalaryRange { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public int ApplicantCount { get; set; }
    public int ShortlistedCount { get; set; }
    public int AverageMatchScore { get; set; }
    public DateTime PostedDate { get; set; }
    public List<string> RequiredSkills { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
}
