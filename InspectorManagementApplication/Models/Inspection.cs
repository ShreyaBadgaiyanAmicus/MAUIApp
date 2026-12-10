
using SQLite;

namespace InspectorManagementApplication.Models;

public class Inspection
{
    // Local SQLite primary key.
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Remote API ID. Can contain numeric or alphanumeric values.
    // Null means this inspection has not yet been created on the API.
    public string? RemoteId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string SiteName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public DateTime ScheduledOn { get; set; }

    public string InspectorName { get; set; } = string.Empty;

    public bool RequiresFollowUp { get; set; }

    // App-managed local file path; never sent to the API because it is device-specific.
    public string? PhotoPath { get; set; }

    // Legacy API field retained for compatibility; notes are stored separately locally.
    public string Notes { get; set; } = string.Empty;

    // Indicates whether this inspection needs synchronization.
    public bool PendingSync { get; set; } = false;
}
