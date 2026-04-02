using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels;
using AspNetProject.ViewModels.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspNetProject.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly ISettingService _settingService;
        private readonly UserManager<AppUser> _userManager;
        public HeaderViewComponent(ISettingService settingService,
                                   UserManager<AppUser> userManager)
        {
            _settingService = settingService;
            _userManager = userManager;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            AppUser? currentUser = null;

            if (User.Identity.IsAuthenticated)
            {
                currentUser = await _userManager.FindByNameAsync(User.Identity.Name);
            }
             
            Dictionary<string, string> settings = await _settingService.GetAllAsync();

            HeaderVM model = new()
            {
                Settings = settings,
                CurrentUser = new UserUIVM
                {
                    FullName = currentUser != null ? currentUser.FullName : ""
                }
            };

            return View(model);
        }
    }
}
