using System.Threading.Tasks;
using System.Windows.Input;
using UaiDasTpn3Pt2.Services;
using UaiDasTpn3Pt2.DataAccess;

namespace UaiDasTpn3Pt2.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly AuthService _authService;
    private readonly ProductService _productService;
    private readonly ActivityLogRepository _logRepository;

    private ViewModelBase _currentView;
    private string _windowTitle = "Sistema de Gestión - UaiDas TP3";

    public MainWindowViewModel(AuthService authService, ProductService productService, ActivityLogRepository logRepository)
    {
        _authService = authService;
        _productService = productService;
        _logRepository = logRepository;

        _currentView = new LoginViewModel(_authService, this);

        // Initialize commands
        LogoutCommand = new AsyncRelayCommand(LogoutAsync);
        NavigateToProductsCommand = new RelayCommand(NavigateToProducts, () => IsLoggedIn);
        NavigateToCategoriesCommand = new RelayCommand(NavigateToCategories, () => IsLoggedIn);
        NavigateToActivityLogCommand = new RelayCommand(NavigateToActivityLog, () => IsLoggedIn);
        NavigateToUserManagementCommand = new RelayCommand(NavigateToUserManagement, () => IsAdmin);
    }

    public ViewModelBase CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public string WindowTitle
    {
        get => _windowTitle;
        set => SetProperty(ref _windowTitle, value);
    }

    public bool IsLoggedIn => _authService.IsLoggedIn;
    public bool IsAdmin => _authService.CurrentUser?.IsAdmin ?? false;
    public string CurrentUserName => _authService.CurrentUser?.Username ?? "No logueado";

    public ICommand LogoutCommand { get; }
    public ICommand NavigateToProductsCommand { get; }
    public ICommand NavigateToCategoriesCommand { get; }
    public ICommand NavigateToActivityLogCommand { get; }
    public ICommand NavigateToUserManagementCommand { get; }

    private void NavigateToLogin()
    {
        CurrentView = new LoginViewModel(_authService, this);
    }

    private void NavigateToProducts()
    {
        if (IsLoggedIn)
        {
            CurrentView = new ProductViewModel(_productService);
        }
    }

    private void NavigateToCategories()
    {
        if (IsLoggedIn)
        {
            CurrentView = new CategoryViewModel(_productService);
        }
    }

    private void NavigateToActivityLog()
    {
        if (IsLoggedIn)
        {
            CurrentView = new ActivityLogViewModel(_logRepository);
        }
    }

    private void NavigateToUserManagement()
    {
        if (IsAdmin)
        {
            CurrentView = new UserManagementViewModel(_authService);
        }
    }

    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(CurrentUserName));

        // Update command availability
        ((RelayCommand)NavigateToProductsCommand).RaiseCanExecuteChanged();
        ((RelayCommand)NavigateToCategoriesCommand).RaiseCanExecuteChanged();
        ((RelayCommand)NavigateToActivityLogCommand).RaiseCanExecuteChanged();
        ((RelayCommand)NavigateToUserManagementCommand).RaiseCanExecuteChanged();

        NavigateToLogin();
    }

    public void OnLoginSuccess()
    {
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(CurrentUserName));

        // Update command availability
        ((RelayCommand)NavigateToProductsCommand).RaiseCanExecuteChanged();
        ((RelayCommand)NavigateToCategoriesCommand).RaiseCanExecuteChanged();
        ((RelayCommand)NavigateToActivityLogCommand).RaiseCanExecuteChanged();
        ((RelayCommand)NavigateToUserManagementCommand).RaiseCanExecuteChanged();

        NavigateToProducts();
    }
}
