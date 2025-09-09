using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace AuthenticationDemo.Models
{
    public class AppUser : IdentityUser
    {
        [PersonalData]
        public required string FirstName { get; set; }
        [PersonalData]
        public required string LastName { get; set; }
    }
}