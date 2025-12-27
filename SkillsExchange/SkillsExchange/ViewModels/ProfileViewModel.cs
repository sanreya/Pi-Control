using System.Collections.Generic;

namespace SkillsExchange.Models
{
    public class ProfileViewModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public List<string> Skills { get; set; }
    }
}
