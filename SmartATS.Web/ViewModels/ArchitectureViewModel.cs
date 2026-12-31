using SmartATS.Web.Models;

namespace SmartATS.Web.ViewModels;

public class ArchitectureViewModel
{
    public IReadOnlyList<DatabaseTableSpec> DatabaseTables { get; set; } = Array.Empty<DatabaseTableSpec>();
    public IReadOnlyList<DevelopmentPhase> Phases { get; set; } = Array.Empty<DevelopmentPhase>();
    public IReadOnlyList<string> ProjectObjectives { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> NonFunctionalRequirements { get; set; } = Array.Empty<string>();
}
