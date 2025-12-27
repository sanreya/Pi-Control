using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SkillExchange2.Areas.Identity.Data;

// Add profile data for application users by adding properties to the SkillExchange2User class
public class SkillExchange2User : IdentityUser
{
    public string UserName { get; set; }
    public string email { get; set; }
}

