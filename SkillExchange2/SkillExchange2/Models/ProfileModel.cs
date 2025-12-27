using System.Collections.Generic;

namespace SkillExchange2.Models
{
    public class ProfileModel
    {
        public int UserId { get; set; } 

        public string UserName { get; set; } 

        public string Email { get; set; } 

        public List<string> UserSkills { get; set; }

        public List<string> RequiredSkills { get; set; } 

    }
}
