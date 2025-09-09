namespace AuthenticationDemo.Models
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;       // was Token
        public string Password { get; set; } = string.Empty;   // was NewPassword
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
