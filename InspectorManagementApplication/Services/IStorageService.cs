using InspectorManagementApplication.Models;

namespace InspectorManagementApplication.Services;

public interface IStorageService
{
    Task<List<Inspection>> GetAllInspectionsAsync();

    Task SaveInspectionsAsync(
        List<Inspection> inspections);

    Task<string> ExportInspectionsAsync(
        List<Inspection> inspections);

    Task<List<Inspection>> ImportInspectionsAsync();
}