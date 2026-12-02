
using System.Text.Json;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using Microsoft.Maui.Storage;

namespace InspectorManagementApplication.Services;

public class InspectionFileService
{
    private readonly IInspectionRepository _repository;

    private const string ExportFileName = "inspections_export.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public InspectionFileService(IInspectionRepository repository)
    {
        _repository = repository;
    }

    // Gets the full path of the export file.
    public string ExportFilePath =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            ExportFileName);

    // Export all inspections to a JSON file.
    public async Task ExportAsync()
    {
        List<Inspection> inspections =
            await _repository.GetAllAsync();

        string json = JsonSerializer.Serialize(
            inspections,
            JsonOptions);

        await File.WriteAllTextAsync(
            ExportFilePath,
            json);
    }

    // Import inspections from the JSON file.
    public async Task<int> ImportAsync()
    {
        if (!File.Exists(ExportFilePath))
        {
            throw new FileNotFoundException(
                "The inspection export file was not found.",
                ExportFilePath);
        }

        string json = await File.ReadAllTextAsync(ExportFilePath);

        List<Inspection> importedInspections =
            JsonSerializer.Deserialize<List<Inspection>>(
                json,
                JsonOptions)
            ?? throw new InvalidDataException(
                "The JSON file does not contain valid inspection data.");

        // Update inspections with matching IDs.
        // Add inspections that do not already exist.
        foreach (Inspection inspection in importedInspections)
        {
            Inspection? existingInspection =
                await _repository.GetByIdAsync(inspection.Id);

            if (existingInspection != null)
            {
                await _repository.UpdateAsync(inspection);
            }
            else
            {
                await _repository.AddAsync(inspection);
            }
        }

        return importedInspections.Count;
    }
}
