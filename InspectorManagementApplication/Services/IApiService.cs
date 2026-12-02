
using InspectorManagementApplication.Models;

namespace InspectorManagementApplication.Services;

public interface IApiService
{
    Task<List<Inspection>> GetInspectionsAsync(
        CancellationToken cancellationToken = default);

    // Remote API IDs can be numeric or alphanumeric strings.
    Task<Inspection?> GetInspectionByIdAsync(
        string id,
        CancellationToken cancellationToken = default);

    Task<Inspection> CreateInspectionAsync(
        Inspection inspection,
        CancellationToken cancellationToken = default);

    Task<Inspection> UpdateInspectionAsync(
        string id,
        Inspection inspection,
        CancellationToken cancellationToken = default);
}
