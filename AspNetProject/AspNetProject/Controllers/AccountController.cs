using AspNetProject.Helpers.Enums;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels.Accounts;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MimeKit.Text;

namespace AspNetProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailService _emailService;
        private readonly IFileService _fileService;
        public AccountController(UserManager<AppUser> userManager,
                                 SignInManager<AppUser> signInManager,
                                 RoleManager<IdentityRole> roleManager,
                                 IEmailService emailService,
                                 IFileService fileService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _emailService = emailService;
            _fileService = fileService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            AppUser user = new()
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.UserName,
            };

            IdentityResult result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(request);
            }

            await _userManager.AddToRoleAsync(user, Roles.Member.ToString());

            string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = Url.Action(nameof(EmailConfirm),"Account", new { userId = user.Id, token }, Request.Scheme);


            var replacements = new Dictionary<string, string>
            {
               { "UserName", user.UserName },
               { "ConfirmationLink", confirmationLink }
            };

            string html = await _fileService.GetTemplateAsync("EmailConfirmation", replacements);

            _emailService.Send(user.Email, "Account confirmation", html);
            return RedirectToAction(nameof(VerifyEmail));
        }

        public async Task<IActionResult> EmailConfirm(string userId, string token)
        {
            if (userId is null || token is null)
            {
                return BadRequest();
            }
            AppUser? user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return NotFound();
            }
            IdentityResult result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return BadRequest();
            }
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult VerifyEmail()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            AppUser? existUser = await _userManager.FindByEmailAsync(request.EmailOrUserName);

            if(existUser is null)
            {
                existUser = await _userManager.FindByNameAsync(request.EmailOrUserName);
            }

            if(existUser is null)
            {
                ModelState.AddModelError(string.Empty, "Login failed");
                return View(request);
            }

            if (!existUser.EmailConfirmed)
            {
                ModelState.AddModelError(string.Empty, "Please confirm your email before logging in");
                return View(request);
            }

            var result = await _userManager.CheckPasswordAsync(existUser, request.Password);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Login failed");
                return View(request);
            }

            await _signInManager.SignInAsync(existUser, false);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> CreateRoles()
        {
            foreach (var role in Enum.GetValues(typeof(Roles)))
            {
                if (!await _roleManager.RoleExistsAsync(role.ToString()))
                {
                    await _roleManager.CreateAsync(new IdentityRole { Name = role.ToString() });
                }
            }

            return Ok();
        }
    }
}
