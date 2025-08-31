using System.ComponentModel.DataAnnotations;

namespace UsersApp.ViewModels
{
    public class ParameterViewModel
    {
        public ParameterViewModel()
        {
            PasswordForm = new ChangeOwnPasswordViewModel();
        }

        public ChangeOwnPasswordViewModel PasswordForm { get; set; }

        public bool IsDarkThemeEnabled { get; set; }

        // Ajoute ici d'autres propriétés pour suppression de compte, préférences, etc.
    }
}
