using AspNetProject.Models;
using AspNetProject.ViewModels.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AccountController(UserManager<AppUser> userManager,
                                 RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var dbUsers = await _userManager.Users.ToListAsync();

            List<UserVM> users = [];

            foreach (var user in dbUsers)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                users.Add(new UserVM
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    UserName = user.UserName,
                    Roles = userRoles.ToArray()
                });

            }
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            await _userManager.DeleteAsync(user);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> AssignRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _roleManager.Roles.ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            var roleCheckVMs = new List<RoleCheckVM>();

            foreach (var role in roles)
            {
                roleCheckVMs.Add(new RoleCheckVM
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    IsSelected = userRoles.Contains(role.Name)
                });
            }

            var assignRoleVM = new AssignRoleVM
            {
                UserId = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                Roles = roleCheckVMs
            };

            return View(assignRoleVM);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(AssignRoleVM model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            // Remove all current roles
            foreach (var role in userRoles)
            {
                await _userManager.RemoveFromRoleAsync(user, role);
            }

            // Add selected roles
            var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName).ToList();

            if (selectedRoles.Any())
            {
                foreach (var roleName in selectedRoles)
                {
                    await _userManager.AddToRoleAsync(user, roleName);
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
