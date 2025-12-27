using System.Collections.Generic;

namespace SkillsExchange.Models
{
    public class SearchViewModel
    {
        public string Skill { get; set; }
        public List<UserViewModel> Users { get; set; }
    }

    public class UserViewModel
    {
        public string Username { get; set; }
        public List<string> Skills { get; set; }
    }
}
