using System.ComponentModel.DataAnnotations;
namespace AuthenticationDemo.Models
{
    public class RegisterViewModel : LoginViewModel

    {

        [Display(Name = "First Name")]

        [Required(ErrorMessage = "Please enter your first name")]

        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]

        [Required(ErrorMessage = "Please enter your last name")]

        public required string LastName { get; set; }

        [Display(Name = "Role Name")]

        [Required(ErrorMessage = "Please select a role")]

        public string RoleName { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]

        [Required(ErrorMessage = "Please enter your phone number")]

        [DataType(DataType.PhoneNumber)]

        public string PhoneNumber { get; set; } = string.Empty;

    }
}