using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using UaiDasTpn3Pt2.Services;

namespace UaiDasTpn3Pt2.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly AuthService _authService;
    private readonly MainWindowViewModel _mainViewModel;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _message = string.Empty;
    private bool _isLoading;

    public LoginViewModel(AuthService authService, MainWindowViewModel mainViewModel)
    {
        _authService = authService;
        _mainViewModel = mainViewModel;
        LoginCommand = new AsyncRelayCommand(LoginAsync);
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "Por favor ingrese usuario y contraseña.";
            return;
        }

        IsLoading = true;
        Message = "Iniciando sesión...";

        try
        {
            LoginResult result = await _authService.LoginAsync(Username, Password);
            Message = result.Message;

            if (result.Success)
            {
                _mainViewModel.OnLoginSuccess();
            }
        }
        catch (Exception ex)
        {
            Message = $"Error al iniciar sesión: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
            Password = string.Empty; // Clear password for security
        }
    }
}

public class AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null) : ICommand
{
    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return !_isExecuting && (canExecute?.Invoke() ?? true);
    }

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        try
        {
            _isExecuting = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            await execute();
        }
        finally
        {
            _isExecuting = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

public class RelayCommand(Action execute, Func<bool>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => execute();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
