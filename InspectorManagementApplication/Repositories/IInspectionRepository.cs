
using InspectorManagementApplication.Models;

namespace InspectorManagementApplication.Repositories;

public interface IInspectionRepository
{
    Task<List<Inspection>> GetAllAsync();

    Task<Inspection?> GetByIdAsync(int id);

    Task AddAsync(Inspection inspection);

    Task UpdateAsync(Inspection inspection);

    Task DeleteAsync(int id);

    // Get inspections that still need to be synchronized with the API.
    Task<List<Inspection>> GetPendingSyncAsync();

    // Mark an inspection as synchronized after a successful API operation.
    Task MarkAsSyncedAsync(int id);
}
