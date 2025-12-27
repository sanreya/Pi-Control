using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkillsExchange.Services
{
    public interface ISkillService
    {
        Task<List<string>> GetUserSkillsAsync(string userId);
    }
}
