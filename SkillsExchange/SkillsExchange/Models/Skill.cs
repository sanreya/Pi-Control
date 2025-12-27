using System.ComponentModel.DataAnnotations;

namespace SkillsExchange.Models
{
    public class Skill
    {
        public int Id { get; set; } // Primary key (int type)
        public string SkillName { get; set; }

        public ICollection<SkillRequest> SkillRequests { get; set; }
    }
}
