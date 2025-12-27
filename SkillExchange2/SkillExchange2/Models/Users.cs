using System.ComponentModel.DataAnnotations;

namespace SkillExchange2.Models
{
    public class Users
    {
        [Key]
        public int userID { get; set; } 

        [Required]
        public string userName { get; set; }
        [Required]
        public string password { get; set; }
        [Required]  
        public string email { get; set; }

        public virtual ICollection<UserSkills> UserSkills { get; set; }
        public virtual ICollection<RequiredSkills> RequiredSkills { get; set; }

    }
}
