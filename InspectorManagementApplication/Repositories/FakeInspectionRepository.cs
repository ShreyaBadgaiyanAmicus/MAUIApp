
using InspectorManagementApplication.Models;

namespace InspectorManagementApplication.Repositories;

public class FakeInspectionRepository : IInspectionRepository
{
    private readonly object _lock = new();

    private readonly List<InspectionNote> _notes = new();

    private readonly List<Inspection> _inspections = new()
    {
        new() { Id = 1, RemoteId = "1", Title = "Safety Equipment Inspection", SiteName = "Pune Industrial Site", Status = "Pending", Priority = "High", ScheduledOn = new DateTime(2026, 11, 18) },
        new() { Id = 2, RemoteId = "2", Title = "Building Maintenance Check", SiteName = "Mumbai Office", Status = "In Progress", Priority = "Medium", ScheduledOn = new DateTime(2026, 11, 18) },
        new() { Id = 3, RemoteId = "3", Title = "Fire Safety Inspection", SiteName = "Chennai Warehouse", Status = "Completed", Priority = "High", ScheduledOn = new DateTime(2026, 11, 17) },
        new() { Id = 4, RemoteId = "4", Title = "Electrical Systems Check", SiteName = "Bengaluru Office", Status = "Pending", Priority = "Low", ScheduledOn = new DateTime(2026, 11, 19) },
        new() { Id = 5, RemoteId = "5", Title = "Quality Compliance Audit", SiteName = "Hyderabad Facility", Status = "In Progress", Priority = "Medium", ScheduledOn = new DateTime(2026, 11, 20) },
        new() { Id = 6, RemoteId = "6", Title = "Fire Extinguisher Check", SiteName = "Pune Warehouse", Status = "Completed", Priority = "High", ScheduledOn = new DateTime(2026, 11, 16) },
        new() { Id = 7, RemoteId = "7", Title = "Emergency Exit Inspection", SiteName = "Mumbai Industrial Site", Status = "Pending", Priority = "High", ScheduledOn = new DateTime(2026, 11, 21) },
        new() { Id = 8, RemoteId = "8", Title = "Machinery Safety Audit", SiteName = "Chennai Factory", Status = "In Progress", Priority = "Medium", ScheduledOn = new DateTime(2026, 11, 22) },
        new() { Id = 9, RemoteId = "9", Title = "Storage Area Inspection", SiteName = "Bengaluru Warehouse", Status = "Completed", Priority = "Low", ScheduledOn = new DateTime(2026, 11, 15) },
        new() { Id = 10, RemoteId = "10", Title = "Electrical Wiring Inspection", SiteName = "Hyderabad Office", Status = "Pending", Priority = "Medium", ScheduledOn = new DateTime(2026, 11, 23) }
    };

    public Task<List<Inspection>> GetAllAsync()
    {
        lock (_lock)
        {
            List<Inspection> result = _inspections
                .Select(CloneInspection)
                .ToList();

            return Task.FromResult(result);
        }
    }

    public Task<Inspection?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            Inspection? inspection = _inspections
                .FirstOrDefault(item => item.Id == id);

            if (inspection != null &&
                !string.IsNullOrWhiteSpace(inspection.Notes) &&
                !_notes.Any(note => note.InspectionId == inspection.Id))
            {
                _notes.Add(new InspectionNote
                {
                    Id = _notes.Count == 0 ? 1 : _notes.Max(note => note.Id) + 1,
                    InspectionId = inspection.Id,
                    Text = inspection.Notes,
                    CreatedAt = DateTime.UtcNow
                });
            }

            return Task.FromResult(
                inspection == null ? null : CloneInspection(inspection));
        }
    }

    public Task AddAsync(Inspection inspection)
    {
        lock (_lock)
        {
            Inspection newInspection = CloneInspection(inspection);

            newInspection.Id = _inspections.Count == 0
                ? 1
                : _inspections.Max(item => item.Id) + 1;

            _inspections.Add(newInspection);

            inspection.Id = newInspection.Id;
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Inspection inspection)
    {
        lock (_lock)
        {
            int index = _inspections.FindIndex(
                item => item.Id == inspection.Id);

            if (index >= 0)
            {
                _inspections[index] = CloneInspection(inspection);
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        lock (_lock)
        {
            Inspection? inspection = _inspections
                .FirstOrDefault(item => item.Id == id);

            if (inspection != null)
            {
                _inspections.Remove(inspection);
                _notes.RemoveAll(note => note.InspectionId == id);
            }
        }

        return Task.CompletedTask;
    }

    public Task<List<InspectionNote>> GetNotesAsync(int inspectionId)
    {
        lock (_lock)
        {
            List<InspectionNote> result = _notes
                .Where(note => note.InspectionId == inspectionId)
                .OrderBy(note => note.CreatedAt)
                .Select(CloneNote)
                .ToList();

            return Task.FromResult(result);
        }
    }

    public Task AddNoteAsync(InspectionNote note)
    {
        lock (_lock)
        {
            InspectionNote newNote = CloneNote(note);
            newNote.Id = _notes.Count == 0
                ? 1
                : _notes.Max(item => item.Id) + 1;
            _notes.Add(newNote);
            note.Id = newNote.Id;
        }

        return Task.CompletedTask;
    }

    public Task UpdateNoteAsync(InspectionNote note)
    {
        lock (_lock)
        {
            int index = _notes.FindIndex(item => item.Id == note.Id);
            if (index >= 0)
            {
                _notes[index] = CloneNote(note);
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteNoteAsync(int noteId)
    {
        lock (_lock)
        {
            _notes.RemoveAll(note => note.Id == noteId);
        }

        return Task.CompletedTask;
    }

    public Task DeleteNotesAsync(int inspectionId)
    {
        lock (_lock)
        {
            _notes.RemoveAll(note => note.InspectionId == inspectionId);
        }

        return Task.CompletedTask;
    }

    public Task<List<Inspection>> GetPendingSyncAsync()
    {
        lock (_lock)
        {
            List<Inspection> pendingInspections = _inspections
                .Where(inspection => inspection.PendingSync)
                .Select(CloneInspection)
                .ToList();

            return Task.FromResult(pendingInspections);
        }
    }

    public Task MarkAsSyncedAsync(int id)
    {
        lock (_lock)
        {
            Inspection? inspection = _inspections
                .FirstOrDefault(item => item.Id == id);

            if (inspection != null)
            {
                inspection.PendingSync = false;
            }
        }

        return Task.CompletedTask;
    }

    private static InspectionNote CloneNote(InspectionNote note)
    {
        return new InspectionNote
        {
            Id = note.Id,
            InspectionId = note.InspectionId,
            Text = note.Text,
            CreatedAt = note.CreatedAt
        };
    }

    private static Inspection CloneInspection(Inspection inspection)
    {
        return new Inspection
        {
            Id = inspection.Id,
            RemoteId = inspection.RemoteId,
            Title = inspection.Title,
            SiteName = inspection.SiteName,
            Status = inspection.Status,
            Priority = inspection.Priority,
            ScheduledOn = inspection.ScheduledOn,
            InspectorName = inspection.InspectorName,
            RequiresFollowUp = inspection.RequiresFollowUp,
            PhotoPath = inspection.PhotoPath,
            Notes = inspection.Notes,
            PendingSync = inspection.PendingSync
        };
    }
}
