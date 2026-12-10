
using InspectorManagementApplication.Models;
using SQLite;

namespace InspectorManagementApplication.Services;

public class InspectionDatabase
{
    private readonly SQLiteAsyncConnection _database;
    private readonly Lazy<Task> _initialization;

    public InspectionDatabase()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "inspections.db3");

        _database = new SQLiteAsyncConnection(databasePath);

        _initialization = new Lazy<Task>(InitializeAsync);
    }

    private async Task InitializeAsync()
    {
        await _database.CreateTableAsync<Inspection>();
        await _database.CreateTableAsync<InspectionNote>();

        List<SQLiteConnection.ColumnInfo> columns =
            await _database.GetTableInfoAsync(nameof(Inspection));

        // Add PendingSync to older databases if necessary.
        bool pendingSyncColumnExists = columns.Any(
            column => column.Name == nameof(Inspection.PendingSync));

        if (!pendingSyncColumnExists)
        {
            await _database.ExecuteAsync(
                "ALTER TABLE Inspection ADD COLUMN PendingSync INTEGER NOT NULL DEFAULT 0");
        }

        columns = await _database.GetTableInfoAsync(nameof(Inspection));

        // Add RemoteId as TEXT for new migrations.
        bool remoteIdColumnExists = columns.Any(
            column => column.Name == nameof(Inspection.RemoteId));

        if (!remoteIdColumnExists)
        {
            await _database.ExecuteAsync(
                "ALTER TABLE Inspection ADD COLUMN RemoteId TEXT NULL");
        }

        // Do not automatically populate RemoteId from local Id.
        // A null RemoteId identifies a locally created record
        // that still needs to be POSTed to the API.

        columns = await _database.GetTableInfoAsync(nameof(Inspection));

        bool followUpColumnExists = columns.Any(
            column => column.Name == nameof(Inspection.RequiresFollowUp));

        if (!followUpColumnExists)
        {
            await _database.ExecuteAsync(
                "ALTER TABLE Inspection ADD COLUMN RequiresFollowUp INTEGER NOT NULL DEFAULT 0");
        }

        columns = await _database.GetTableInfoAsync(nameof(Inspection));

        bool photoPathColumnExists = columns.Any(
            column => column.Name == nameof(Inspection.PhotoPath));

        if (!photoPathColumnExists)
        {
            await _database.ExecuteAsync(
                "ALTER TABLE Inspection ADD COLUMN PhotoPath TEXT NULL");
        }

        await MigrateLegacyNotesAsync();

        int inspectionCount = await _database
            .Table<Inspection>()
            .CountAsync();

        if (inspectionCount == 0)
        {
            List<Inspection> sampleInspections = new()
            {
                new()
                {
                    Id = 1,
                    RemoteId = "1",
                    Title = "Safety Equipment Inspection",
                    SiteName = "Pune Industrial Site",
                    Status = "Pending",
                    Priority = "High",
                    ScheduledOn = new DateTime(2026, 11, 18)
                },
                new()
                {
                    Id = 2,
                    RemoteId = "2",
                    Title = "Building Maintenance Check",
                    SiteName = "Mumbai Office",
                    Status = "In Progress",
                    Priority = "Medium",
                    ScheduledOn = new DateTime(2026, 11, 18)
                },
                new()
                {
                    Id = 3,
                    RemoteId = "3",
                    Title = "Fire Safety Inspection",
                    SiteName = "Chennai Warehouse",
                    Status = "Completed",
                    Priority = "High",
                    ScheduledOn = new DateTime(2026, 11, 17)
                },
                new()
                {
                    Id = 4,
                    RemoteId = "4",
                    Title = "Electrical Systems Check",
                    SiteName = "Bengaluru Office",
                    Status = "Pending",
                    Priority = "Low",
                    ScheduledOn = new DateTime(2026, 11, 19)
                },
                new()
                {
                    Id = 5,
                    RemoteId = "5",
                    Title = "Quality Compliance Audit",
                    SiteName = "Hyderabad Facility",
                    Status = "In Progress",
                    Priority = "Medium",
                    ScheduledOn = new DateTime(2026, 11, 20)
                },
                new()
                {
                    Id = 6,
                    RemoteId = "6",
                    Title = "Fire Extinguisher Check",
                    SiteName = "Pune Warehouse",
                    Status = "Completed",
                    Priority = "High",
                    ScheduledOn = new DateTime(2026, 11, 16)
                },
                new()
                {
                    Id = 7,
                    RemoteId = "7",
                    Title = "Emergency Exit Inspection",
                    SiteName = "Mumbai Industrial Site",
                    Status = "Pending",
                    Priority = "High",
                    ScheduledOn = new DateTime(2026, 11, 21)
                },
                new()
                {
                    Id = 8,
                    RemoteId = "8",
                    Title = "Machinery Safety Audit",
                    SiteName = "Chennai Factory",
                    Status = "In Progress",
                    Priority = "Medium",
                    ScheduledOn = new DateTime(2026, 11, 22)
                },
                new()
                {
                    Id = 9,
                    RemoteId = "9",
                    Title = "Storage Area Inspection",
                    SiteName = "Bengaluru Warehouse",
                    Status = "Completed",
                    Priority = "Low",
                    ScheduledOn = new DateTime(2026, 11, 15)
                },
                new()
                {
                    Id = 10,
                    RemoteId = "10",
                    Title = "Electrical Wiring Inspection",
                    SiteName = "Hyderabad Office",
                    Status = "Pending",
                    Priority = "Medium",
                    ScheduledOn = new DateTime(2026, 11, 23)
                }
            };

            await _database.InsertAllAsync(sampleInspections);
        }
    }

    private async Task MigrateLegacyNotesAsync()
    {
        List<Inspection> inspections = await _database
            .Table<Inspection>()
            .ToListAsync();

        foreach (Inspection inspection in inspections)
        {
            if (string.IsNullOrWhiteSpace(inspection.Notes))
                continue;

            int noteCount = await _database
                .Table<InspectionNote>()
                .Where(note => note.InspectionId == inspection.Id)
                .CountAsync();

            if (noteCount == 0)
            {
                await _database.InsertAsync(new InspectionNote
                {
                    InspectionId = inspection.Id,
                    Text = inspection.Notes,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }
    }

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        await _initialization.Value;

        return _database;
    }
}
