
using InspectorManagementApplication.DTOs;
using InspectorManagementApplication.Models;

namespace InspectorManagementApplication.Mappers;

public static class InspectionMapper
{
    // Converts API DTO into the application model.
    public static Inspection ToModel(InspectionDto dto)
    {
        return new Inspection
        {
            // Keep the API ID separate from the local SQLite ID.
            RemoteId = dto.Id,

            Title = dto.Title,
            SiteName = dto.SiteName,
            Status = dto.Status,
            Priority = dto.Priority,
            ScheduledOn = dto.ScheduledOn,
            InspectorName = dto.InspectorName,
            RequiresFollowUp = dto.RequiresFollowUp,
            Notes = dto.Notes,

            // API records are already synchronized.
            PendingSync = false
        };
    }

    // Converts application model into API DTO.
    public static InspectionDto ToDto(Inspection inspection)
    {
        return new InspectionDto
        {
            // Null for new records; actual remote ID for existing records.
            Id = inspection.RemoteId,

            Title = inspection.Title,
            SiteName = inspection.SiteName,
            Status = inspection.Status,
            Priority = inspection.Priority,
            ScheduledOn = inspection.ScheduledOn,
            InspectorName = inspection.InspectorName,
            RequiresFollowUp = inspection.RequiresFollowUp,
            Notes = inspection.Notes
        };
    }
}
