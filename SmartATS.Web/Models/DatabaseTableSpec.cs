namespace SmartATS.Web.Models;

public class DatabaseColumnSpec
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public string Constraint { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class DatabaseTableSpec
{
    public string TableName { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TargetPhase { get; set; } = "Phase 2";
    public List<DatabaseColumnSpec> Columns { get; set; } = new();
}
