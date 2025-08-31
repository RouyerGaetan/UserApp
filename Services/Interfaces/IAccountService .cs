using UserApp.Models;
using UsersApp.ViewModels;

namespace UserApp.Services.Interfaces
{
    public interface IAccountService
    {
        Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterUserAsync(RegisterViewModel model);
        Task<bool> LoginUserAsync(LoginViewModel model);
        Task<User?> GetUserByEmailAsync(string email);

        // Changement via email (reset/admin)
        Task<bool> ChangePasswordAsync(ChangePasswordViewModel model);

        // Changement par utilisateur connecté (avec ancien mot de passe)
        Task<bool> ChangePasswordAsync(User user, string currentPassword, string newPassword);

        Task LogoutAsync();
    }
}
