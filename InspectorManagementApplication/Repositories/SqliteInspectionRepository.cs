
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

        return await connection
            .Table<Inspection>()
            .Where(inspection => inspection.Id == id)
            .FirstOrDefaultAsync();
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

        await connection.DeleteAsync<Inspection>(id);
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
