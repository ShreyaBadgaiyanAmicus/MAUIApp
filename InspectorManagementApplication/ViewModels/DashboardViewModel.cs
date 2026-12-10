
using System.Collections.ObjectModel;
using InspectorManagementApplication.Models;
using InspectorManagementApplication.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace InspectorManagementApplication.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly IInspectionRepository _repository;
    private readonly ILogger<DashboardViewModel> _logger;

    private bool _isBusy;
    private int _totalInspections;
    private int _pendingInspections;
    private int _inProgressInspections;
    private int _completedInspections;
    private int _todayInspections;
    private bool _hasTopInspections;

    public ObservableCollection<Inspection> TopInspections { get; } = new();

    public bool HasTopInspections
    {
        get => _hasTopInspections;
        private set => SetProperty(ref _hasTopInspections, value);
    }

    public int TotalInspections
    {
        get => _totalInspections;
        set => SetProperty(ref _totalInspections, value);
    }

    public int PendingInspections
    {
        get => _pendingInspections;
        set => SetProperty(ref _pendingInspections, value);
    }

    public int InProgressInspections
    {
        get => _inProgressInspections;
        set => SetProperty(ref _inProgressInspections, value);
    }

    public int CompletedInspections
    {
        get => _completedInspections;
        set => SetProperty(ref _completedInspections, value);
    }

    public int TodayInspections
    {
        get => _todayInspections;
        set => SetProperty(ref _todayInspections, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public DashboardViewModel(
        IInspectionRepository repository,
        ILogger<DashboardViewModel>? logger = null)
    {
        _repository = repository;
        _logger = logger ?? NullLogger<DashboardViewModel>.Instance;
    }

    public async Task LoadDashboardAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            // Retrieve inspections from the repository.
            List<Inspection> inspections =
                await _repository.GetAllAsync();

            // Show the first three locally stored inspections from the API data.
            TopInspections.Clear();
            foreach (Inspection inspection in inspections.Take(3))
            {
                TopInspections.Add(inspection);
            }
            HasTopInspections = TopInspections.Count > 0;

            // Calculate total inspections.
            TotalInspections = inspections.Count;

            // Calculate inspections by status.
            PendingInspections = inspections.Count(
                inspection => inspection.Status == "Pending");

            InProgressInspections = inspections.Count(
                inspection => inspection.Status == "In Progress");

            CompletedInspections = inspections.Count(
                inspection => inspection.Status == "Completed");

            // Calculate inspections scheduled for today.
            TodayInspections = inspections.Count(
                inspection =>
                    inspection.ScheduledOn.Date == DateTime.Today);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Dashboard statistics could not be loaded.");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
