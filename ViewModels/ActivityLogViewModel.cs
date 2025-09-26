using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using UaiDasTpn3Pt2.DataAccess;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.ViewModels;

public class ActivityLogViewModel : ViewModelBase
{
    private readonly ActivityLogRepository _logRepository;

    private ObservableCollection<ActivityLog> _logs = new();
    private ActivityLog? _selectedLog;
    private string _searchText = string.Empty;
    private DateTime _startDate = DateTime.Today.AddDays(-30);
    private DateTime _endDate = DateTime.Today;
    private string _message = string.Empty;

    // Constructor for runtime
    public ActivityLogViewModel(ActivityLogRepository logRepository)
    {
        _logRepository = logRepository;

        RefreshCommand = new AsyncRelayCommand(LoadLogsAsync);
        SearchCommand = new AsyncRelayCommand(SearchLogsAsync);
        FilterByDateCommand = new AsyncRelayCommand(FilterByDateAsync);

        // Fix: Use async Task.Run to properly await the initial load
        _ = Task.Run(async () => await LoadLogsAsync());
    }

    public ObservableCollection<ActivityLog> Logs
    {
        get => _logs;
        set => SetProperty(ref _logs, value);
    }

    public ActivityLog? SelectedLog
    {
        get => _selectedLog;
        set => SetProperty(ref _selectedLog, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public DateTime StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }

    public DateTime EndDate
    {
        get => _endDate;
        set => SetProperty(ref _endDate, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand FilterByDateCommand { get; }

    private async Task LoadLogsAsync()
    {
        try
        {
            Message = "Cargando logs...";
            List<ActivityLog> logs = await _logRepository.GetAllLogsAsync();
            Logs = new ObservableCollection<ActivityLog>(logs);
            Message = $"Se cargaron {logs.Count} registros.";
        }
        catch (Exception ex)
        {
            Message = $"Error al cargar logs: {ex.Message}";
        }
    }

    private async Task SearchLogsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadLogsAsync();
            return;
        }

        try
        {
            Message = "Buscando...";
            List<ActivityLog> logs = await _logRepository.GetLogsByUserAsync(SearchText);
            Logs = new ObservableCollection<ActivityLog>(logs);
            Message = $"Se encontraron {logs.Count} registros para el usuario '{SearchText}'.";
        }
        catch (Exception ex)
        {
            Message = $"Error en la búsqueda: {ex.Message}";
        }
    }

    private async Task FilterByDateAsync()
    {
        try
        {
            Message = "Filtrando por fecha...";
            List<ActivityLog> logs = await _logRepository.GetLogsByDateRangeAsync(StartDate, EndDate.AddDays(1));
            Logs = new ObservableCollection<ActivityLog>(logs);
            Message = $"Se encontraron {logs.Count} registros entre {StartDate:dd/MM/yyyy} y {EndDate:dd/MM/yyyy}.";
        }
        catch (Exception ex)
        {
            Message = $"Error al filtrar: {ex.Message}";
        }
    }
}
