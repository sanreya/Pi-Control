using System.ComponentModel.DataAnnotations;

namespace SkillExchange2.Models
{
    public class Skills
    {
        [Key]
        public int SkillId { get; set; }
        public string SkillName { get; set; }

        public virtual ICollection<UserSkills> UserSkills { get; set; }
        public virtual ICollection<RequiredSkills> RequiredSkills { get; set; }
    }

}
