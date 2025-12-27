using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SkillsExchange.Models
{
    public class User : IdentityUser
    {
        [Key]
        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        [StringLength(255)]
        public string Email { get; set; }

        public virtual ICollection<Skill> Skills { get; set; }
        public virtual ICollection<SkillRequest> SkillRequests { get; set; }
    }
}
