
using System.Text.Json.Serialization;

namespace InspectorManagementApplication.DTOs;

public class InspectionDto
{
    // String supports both numeric and alphanumeric json-server IDs.
    // Null IDs are omitted from POST requests.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string SiteName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public DateTime ScheduledOn { get; set; }

    public string InspectorName { get; set; } = string.Empty;

    public bool RequiresFollowUp { get; set; }

    public string Notes { get; set; } = string.Empty;
}
