using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SkillsExchange.Models;
using SkillsExchange.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace SkillsExchange.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ISkillService _skillService;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, ISkillService skillService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _skillService = skillService;
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserName = model.Username,
                    Email = model.Email
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Profile");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }


        public IActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, isPersistent: false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Profile");
                }
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }


        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                
                return RedirectToAction("Login");
            }

            var model = new ProfileViewModel
            {
                Username = user.UserName,
                Email = user.Email,
                Skills = await _skillService.GetUserSkillsAsync(user.Id) 
            };

            return View(model);
        }


        

        [HttpGet]
        public async Task<IActionResult> TestAddUser()
        {
            // Define a test user
            var testUser = new User
            {
                UserName = "testuser",
                Email = "testuser@example.com"
            };

            // Attempt to create the user
            var result = await _userManager.CreateAsync(testUser, "Test@1234");

            // Check if user creation was successful
            if (result.Succeeded)
            {
                return Content("User added successfully.");
            }

            // If there were errors, return them
            var errors = string.Join(", ", result.Errors);
            return Content($"Failed to add user: {errors}");
        }
    }
}
