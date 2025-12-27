using Microsoft.AspNetCore.Mvc;
using SkillsExchange.Models;
using System.Collections.Generic;

namespace SkillsExchange.Controllers
{
    public class HomeController : Controller
    {
        // GET: /Home/Search
        public IActionResult Search(string skill)
        {
            var model = new SearchViewModel
            {
                Skill = skill,
                Users = new List<UserViewModel>() // Populate with actual search results
            };
            return View(model);
        }

        // POST: /Home/Request
        [HttpPost]
        public IActionResult Request(RequestViewModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Profile", "Account"); // Redirect to the Profile action in AccountController
            }
            return View(model);
        }
    }
}
