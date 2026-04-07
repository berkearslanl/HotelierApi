using HotelierProject.EntityLayer.Concrete;
using HotelierProject.WebUI.Models.Setting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HotelierProject.WebUI.Controllers
{
    public class SettingsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public SettingsController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            UserSettingsViewModel userSettingsViewModel = new UserSettingsViewModel();
            userSettingsViewModel.Name = user.Name;
            userSettingsViewModel.Surname = user.Surname;
            userSettingsViewModel.Username = user.UserName;
            userSettingsViewModel.Email = user.Email;
            return View(userSettingsViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Index(UserSettingsViewModel userSettingsViewModel)
        {
            if (userSettingsViewModel.Password == userSettingsViewModel.ConfirmPassword)
            {
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                user.Name = userSettingsViewModel.Name;
                user.Surname = userSettingsViewModel.Surname;
                user.Email = userSettingsViewModel.Email;
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, userSettingsViewModel.Password);
                await _userManager.UpdateAsync(user);
                return RedirectToAction("Index", "Login");
            }
            return View();
        }
    }
}
