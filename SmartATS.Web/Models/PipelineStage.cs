namespace SmartATS.Web.Models;

public class PipelineStage
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Percentage { get; set; }
    public string ColorClass { get; set; } = "stage-indigo";
}
