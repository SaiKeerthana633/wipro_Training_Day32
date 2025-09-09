namespace AuthenticationDemo.Models
{
    public class VerifyContactViewModel
    {
        public string ContactType { get; set; } = string.Empty;
        public string ContactValue { get; set; } = string.Empty;
        public string VerificationCode { get; set; } = string.Empty;

        // Added to match controller usage
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
