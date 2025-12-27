using Microsoft.AspNetCore.Mvc;
using SkillExchange2.Data;
using SkillExchange2.Models;
using System.Linq;

namespace SkillExchange2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display user profile
        public IActionResult Profile(int userId)
        {
            var user = _context.Users
                .Where(u => u.userID == userId)
                .Select(u => new ProfileModel
                {
                    UserId = u.userID,
                    UserName = u.userName,
                    Email = u.email,
                    UserSkills = u.UserSkills.Select(us => us.Skill.SkillName).ToList(),
                    RequiredSkills = u.RequiredSkills.Select(rs => rs.Skill.SkillName).ToList()
                })
                .FirstOrDefault();

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // Add a user skill
        [HttpPost]
        public IActionResult AddUserSkill(int userId, string skillName)
        {
            var skill = _context.Skills.FirstOrDefault(s => s.SkillName == skillName);
            if (skill == null)
            {
                skill = new Skills { SkillName = skillName };
                _context.Skills.Add(skill);
                _context.SaveChanges();
            }

            var userSkill = new UserSkills { UserId = userId, SkillId = skill.SkillId };
            if (!_context.UserSkills.Any(us => us.UserId == userId && us.SkillId == skill.SkillId))
            {
                _context.UserSkills.Add(userSkill);
                _context.SaveChanges();
            }

            return RedirectToAction("Profile", new { userId });
        }

        // Add a required skill
        [HttpPost]
        public IActionResult AddRequiredSkill(int userId, string skillName)
        {
            var skill = _context.Skills.FirstOrDefault(s => s.SkillName == skillName);
            if (skill == null)
            {
                skill = new Skills { SkillName = skillName };
                _context.Skills.Add(skill);
                _context.SaveChanges();
            }

            var requiredSkill = new RequiredSkills { UserId = userId, SkillId = skill.SkillId };
            if (!_context.RequiredSkills.Any(rs => rs.UserId == userId && rs.SkillId == skill.SkillId))
            {
                _context.RequiredSkills.Add(requiredSkill);
                _context.SaveChanges();
            }

            return RedirectToAction("Profile", new { userId });
        }
    }
}
