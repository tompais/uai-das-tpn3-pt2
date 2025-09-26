using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using UaiDasTpn3Pt2.Models;
using UaiDasTpn3Pt2.Services;
using UaiDasTpn3Pt2.DataAccess;

namespace UaiDasTpn3Pt2.ViewModels;

public class UserManagementViewModel : ViewModelBase
{
    private readonly AuthService _authService;
    private readonly UserRepository _userRepository;

    private ObservableCollection<User> _users = new();
    private User? _selectedUser;
    private string _newUsername = string.Empty;
    private string _newPassword = string.Empty;
    private bool _newUserIsAdmin;
    private string _message = string.Empty;

    // Constructor for runtime
    public UserManagementViewModel(AuthService authService)
    {
        _authService = authService;
        _userRepository = new UserRepository(new DatabaseConnection());

        UnblockUserCommand = new AsyncRelayCommand(UnblockUserAsync, () => SelectedUser != null && SelectedUser.IsBlocked);
        CreateUserCommand = new AsyncRelayCommand(CreateUserAsync);
        RefreshCommand = new AsyncRelayCommand(LoadUsersAsync);

        _ = LoadUsersAsync();
    }

    public ObservableCollection<User> Users
    {
        get => _users;
        set => SetProperty(ref _users, value);
    }

    public User? SelectedUser
    {
        get => _selectedUser;
        set => SetProperty(ref _selectedUser, value);
    }

    public string NewUsername
    {
        get => _newUsername;
        set => SetProperty(ref _newUsername, value);
    }

    public string NewPassword
    {
        get => _newPassword;
        set => SetProperty(ref _newPassword, value);
    }

    public bool NewUserIsAdmin
    {
        get => _newUserIsAdmin;
        set => SetProperty(ref _newUserIsAdmin, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand UnblockUserCommand { get; }
    public ICommand CreateUserCommand { get; }
    public ICommand RefreshCommand { get; }

    private async Task LoadUsersAsync()
    {
        try
        {
            Message = "Cargando usuarios...";
            List<User> users = await _userRepository.GetAllUsersAsync();
            Users = new ObservableCollection<User>(users);
            Message = $"Se cargaron {users.Count} usuarios.";
        }
        catch (Exception ex)
        {
            Message = $"Error al cargar usuarios: {ex.Message}";
        }
    }

    private async Task UnblockUserAsync()
    {
        if (SelectedUser is not { IsBlocked: true })
        {
            return;
        }

        try
        {
            bool success = await _authService.UnblockUserAsync(SelectedUser.Username);
            if (success)
            {
                Message = $"Usuario {SelectedUser.Username} desbloqueado exitosamente.";
                await LoadUsersAsync();
            }
            else
            {
                Message = "Error al desbloquear el usuario.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    private async Task CreateUserAsync()
    {
        if (!ValidateForm())
        {
            return;
        }

        try
        {
            bool success = await _authService.CreateUserAsync(NewUsername, NewPassword, NewUserIsAdmin);
            if (success)
            {
                Message = $"Usuario {NewUsername} creado exitosamente.";
                ClearForm();
                await LoadUsersAsync();
            }
            else
            {
                Message = "Error al crear el usuario. El nombre de usuario puede estar en uso.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    private void ClearForm()
    {
        NewUsername = string.Empty;
        NewPassword = string.Empty;
        NewUserIsAdmin = false;
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(NewUsername))
        {
            Message = "El nombre de usuario es requerido.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            Message = "La contraseña es requerida.";
            return false;
        }

        if (NewPassword.Length >= 6)
        {
            return true;
        }

        Message = "La contraseña debe tener al menos 6 caracteres.";
        return false;

    }
}
