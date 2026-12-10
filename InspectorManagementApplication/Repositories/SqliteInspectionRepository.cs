
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Services;

namespace InspectorManagementApplication.Repositories;

public class SqliteInspectionRepository : IInspectionRepository
{
    private readonly InspectionDatabase _database;

    public SqliteInspectionRepository(InspectionDatabase database)
    {
        _database = database;
    }

    public async Task<List<Inspection>> GetAllAsync()
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        return await connection
            .Table<Inspection>()
            .ToListAsync();
    }

    public async Task<Inspection?> GetByIdAsync(int id)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        Inspection? inspection = await connection
            .Table<Inspection>()
            .Where(item => item.Id == id)
            .FirstOrDefaultAsync();

        if (inspection != null && !string.IsNullOrWhiteSpace(inspection.Notes))
        {
            int noteCount = await connection
                .Table<InspectionNote>()
                .Where(note => note.InspectionId == inspection.Id)
                .CountAsync();

            if (noteCount == 0)
            {
                await connection.InsertAsync(new InspectionNote
                {
                    InspectionId = inspection.Id,
                    Text = inspection.Notes,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        return inspection;
    }

    public async Task AddAsync(Inspection inspection)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        await connection.InsertAsync(inspection);
    }

    public async Task UpdateAsync(Inspection inspection)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        await connection.UpdateAsync(inspection);
    }

    public async Task DeleteAsync(int id)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        List<InspectionNote> notes = await connection
            .Table<InspectionNote>()
            .Where(note => note.InspectionId == id)
            .ToListAsync();

        foreach (InspectionNote note in notes)
        {
            await connection.DeleteAsync<InspectionNote>(note.Id);
        }

        await connection.DeleteAsync<Inspection>(id);
    }

    public async Task<List<InspectionNote>> GetNotesAsync(int inspectionId)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        return await connection
            .Table<InspectionNote>()
            .Where(note => note.InspectionId == inspectionId)
            .OrderBy(note => note.CreatedAt)
            .ToListAsync();
    }

    public async Task AddNoteAsync(InspectionNote note)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        await connection.InsertAsync(note);
    }

    public async Task UpdateNoteAsync(InspectionNote note)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        await connection.UpdateAsync(note);
    }

    public async Task DeleteNoteAsync(int noteId)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        await connection.DeleteAsync<InspectionNote>(noteId);
    }

    public async Task DeleteNotesAsync(int inspectionId)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        List<InspectionNote> notes = await connection
            .Table<InspectionNote>()
            .Where(note => note.InspectionId == inspectionId)
            .ToListAsync();

        foreach (InspectionNote note in notes)
        {
            await connection.DeleteAsync<InspectionNote>(note.Id);
        }
    }

    public async Task<List<Inspection>> GetPendingSyncAsync()
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        return await connection
            .Table<Inspection>()
            .Where(inspection => inspection.PendingSync)
            .ToListAsync();
    }

    public async Task MarkAsSyncedAsync(int id)
    {
        SQLite.SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        Inspection? inspection = await connection
            .Table<Inspection>()
            .Where(item => item.Id == id)
            .FirstOrDefaultAsync();

        if (inspection == null)
            return;

        inspection.PendingSync = false;

        await connection.UpdateAsync(inspection);
    }
}
