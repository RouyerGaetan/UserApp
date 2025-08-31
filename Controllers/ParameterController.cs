using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserApp.Services.Interfaces;
using UsersApp.ViewModels;
using System.Threading.Tasks;

namespace UserApp.Controllers
{
    [Authorize]
    public class ParametresController : Controller
    {
        private readonly IAccountService _accountService;

        public ParametresController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetParametresPartial()
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = await _accountService.GetUserByEmailAsync(email);

            var model = new ParameterViewModel
            {
                PasswordForm = new ChangeOwnPasswordViewModel(),
                IsDarkThemeEnabled = user?.IsDarkThemeEnabled ?? false
            };

            return PartialView("~/Views/Home/Partials/Shared/_Parameter.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangeOwnPasswordViewModel model)
        {
            var email = User.FindFirstValue(ClaimTypes.Name);
            var user = await _accountService.GetUserByEmailAsync(email);

            if (!ModelState.IsValid || user == null)
            {
                if (user == null)
                    ModelState.AddModelError("", "Utilisateur non trouvé.");

                var errorVm = new ParameterViewModel
                {
                    PasswordForm = model,
                    IsDarkThemeEnabled = user?.IsDarkThemeEnabled ?? false
                };
                return PartialView("~/Views/Home/Partials/Shared/_Parameter.cshtml", errorVm);
            }

            bool success = await _accountService.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!success)
            {
                ModelState.AddModelError("", "Mot de passe actuel incorrect ou erreur lors du changement.");
                var failVm = new ParameterViewModel
                {
                    PasswordForm = model,
                    IsDarkThemeEnabled = user.IsDarkThemeEnabled
                };
                return PartialView("~/Views/Home/Partials/Shared/_Parameter.cshtml", failVm);
            }

            ViewBag.SuccessMessage = "Mot de passe modifié avec succès.";
            var successVm = new ParameterViewModel
            {
                PasswordForm = new ChangeOwnPasswordViewModel(),
                IsDarkThemeEnabled = user.IsDarkThemeEnabled
            };
            return PartialView("~/Views/Home/Partials/Shared/_Parameter.cshtml", successVm);
        }
    }
}
