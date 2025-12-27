using System;
using System.ComponentModel.DataAnnotations;

namespace SkillsExchange.Models
{
    public class SkillRequest
    {
        public int RequestId { get; set; } 
        public string UserId { get; set; }  
        public int SkillId { get; set; }  
        public User User { get; set; }  
        public Skill Skill { get; set; }
    }

}
