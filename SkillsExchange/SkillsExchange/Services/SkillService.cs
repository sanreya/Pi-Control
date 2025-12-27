using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkillsExchange.Data;

namespace SkillsExchange.Services
{
    public class SkillService : ISkillService
    {
        private readonly ApplicationDbContext _context;

        public SkillService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> GetUserSkillsAsync(string userId)
        {
            return await _context.SkillRequests
                .Where(sr => sr.UserId == userId)  
                .Select(sr => sr.Skill.SkillName)      
                .ToListAsync();
        }

    }
}
