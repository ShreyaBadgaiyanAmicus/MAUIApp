
using InspectorManagementApplication.Models;
using SQLite;

namespace InspectorManagementApplication.Services;

public class PerformanceTestDataSeeder
{
    private const int TargetRecordCount = 500;
    private const string TestPrefix = "PERF_TEST_";

    private readonly InspectionDatabase _database;

    public PerformanceTestDataSeeder(InspectionDatabase database)
    {
        _database = database;
    }

    public async Task<int> SeedAsync()
    {
        SQLiteAsyncConnection connection =
            await _database.GetConnectionAsync();

        List<Inspection> existingTestRecords = await connection
            .Table<Inspection>()
            .Where(inspection =>
                inspection.Title.StartsWith(TestPrefix))
            .ToListAsync();

        int recordsToAdd =
            TargetRecordCount - existingTestRecords.Count;

        if (recordsToAdd <= 0)
            return 0;

        List<Inspection> newRecords = new();

        string[] statuses =
        {
            "Pending",
            "In Progress",
            "Completed"
        };

        string[] priorities =
        {
            "Low",
            "Medium",
            "High"
        };

        string[] sites =
        {
            "Ahmedabad Office",
            "Mumbai Warehouse",
            "Delhi Branch",
            "Pune Facility",
            "Bangalore Office"
        };

        string[] inspectors =
        {
            "Alex Morgan",
            "John Smith",
            "Emily Davis",
            "Michael Brown",
            "Sarah Wilson"
        };

        for (int i = existingTestRecords.Count;
             i < TargetRecordCount;
             i++)
        {
            Inspection inspection = new()
            {
                Title = $"{TestPrefix}{i + 1:D4}",
                SiteName = sites[i % sites.Length],
                Status = statuses[i % statuses.Length],
                Priority = priorities[i % priorities.Length],
                ScheduledOn = DateTime.Today.AddDays(i % 30),
                InspectorName = inspectors[i % inspectors.Length],
                RequiresFollowUp = i % 5 == 0,
                PhotoPath = null,
                Notes = $"Performance test inspection {i + 1}.",
                RemoteId = null,
                PendingSync = false
            };

            newRecords.Add(inspection);
        }

        await connection.InsertAllAsync(newRecords);

        return newRecords.Count;
    }
}
