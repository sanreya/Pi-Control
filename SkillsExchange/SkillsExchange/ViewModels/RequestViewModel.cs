using System.ComponentModel.DataAnnotations;

namespace SkillsExchange.Models
{
    public class RequestViewModel
    {
        [Required]
        [Display(Name = "Recipient Username")]
        public string RecipientUsername { get; set; }

        [Required]
        [Display(Name = "Skill Requested")]
        public string SkillRequested { get; set; }
    }
}
