using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UaiDasTpn3Pt2.DataAccess;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.Services;

public class AuthService(UserRepository userRepository, ActivityLogRepository logRepository)
{
    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        User? user = await userRepository.GetByUsernameAsync(username);

        if (user == null)
        {
            await logRepository.LogActivityAsync("Login Failed", username, "User not found");
            return new LoginResult { Success = false, Message = "Usuario no encontrado." };
        }

        if (user.IsBlocked)
        {
            await logRepository.LogActivityAsync("Login Blocked", username, "User is blocked");
            return new LoginResult { Success = false, Message = "Usuario bloqueado. Contacte al administrador." };
        }

        string hashedPassword = UserRepository.HashPassword(password);
        if (user.PasswordHash != hashedPassword)
        {
            int newFailedAttempts = user.FailedLoginAttempts + 1;
            await userRepository.UpdateFailedLoginAttemptsAsync(user.Id, newFailedAttempts);

            if (newFailedAttempts >= 3)
            {
                await logRepository.LogActivityAsync("User Blocked", username, $"User blocked after {newFailedAttempts} failed attempts");
                return new LoginResult { Success = false, Message = "Usuario bloqueado después de 3 intentos fallidos." };
            }

            await logRepository.LogActivityAsync("Login Failed", username, $"Wrong password - Attempt {newFailedAttempts}");
            return new LoginResult { Success = false, Message = $"Contraseña incorrecta. Intento {newFailedAttempts} de 3." };
        }

        // Login successful
        await userRepository.UpdateLastLoginAsync(user.Id);
        await logRepository.LogActivityAsync("Login", username, "Successful login");

        CurrentUser = user;
        return new LoginResult { Success = true, Message = "Login exitoso." };
    }

    public async Task LogoutAsync()
    {
        if (CurrentUser != null)
        {
            await logRepository.LogActivityAsync("Logout", CurrentUser.Username, "User logged out");
            CurrentUser = null;
        }
    }

    public async Task<bool> UnblockUserAsync(string username)
    {
        if (CurrentUser == null || !CurrentUser.IsAdmin)
        {
            return false;
        }

        User? user = await userRepository.GetByUsernameAsync(username);
        if (user == null)
        {
            return false;
        }

        bool result = await userRepository.UnblockUserAsync(user.Id);
        if (result)
        {
            await logRepository.LogActivityAsync("User Unblocked", CurrentUser.Username, $"Unblocked user: {username}");
        }

        return result;
    }

    public async Task<bool> CreateUserAsync(string username, string password, bool isAdmin = false)
    {
        if (CurrentUser == null || !CurrentUser.IsAdmin)
        {
            return false;
        }

        User? existingUser = await userRepository.GetByUsernameAsync(username);
        if (existingUser != null)
        {
            return false;
        }

        var user = new User
        {
            Username = username,
            PasswordHash = UserRepository.HashPassword(password),
            IsBlocked = false,
            FailedLoginAttempts = 0,
            IsAdmin = isAdmin,
            CreatedAt = DateTime.Now
        };

        bool result = await userRepository.CreateUserAsync(user);
        if (result)
        {
            await logRepository.LogActivityAsync("User Created", CurrentUser.Username, $"Created user: {username}");
        }

        return result;
    }
}

public class LoginResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
}
