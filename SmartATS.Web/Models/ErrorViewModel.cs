namespace SmartATS.Web.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public int? StatusCode { get; set; }
    public string Title { get; set; } = "Something went wrong";
    public string Message { get; set; } = "An unexpected error occurred while processing your request.";
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
