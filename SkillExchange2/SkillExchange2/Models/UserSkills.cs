    using System.ComponentModel.DataAnnotations.Schema;

    namespace SkillExchange2.Models
    {
        public class UserSkills
        {
            [ForeignKey("UserId")]
            public int UserId { get; set; }

            [ForeignKey("SkillId")]
            public int SkillId { get; set; }

            public virtual Users User { get; set; }
            public virtual Skills Skill { get; set; }
    }
    }
