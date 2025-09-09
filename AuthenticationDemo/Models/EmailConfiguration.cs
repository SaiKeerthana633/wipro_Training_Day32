namespace AuthenticationDemo.Models
{
    public class EmailConfiguration
    {
        public string SenderEmail { get; set; } = "noreply.testpk@gmail.com";
        public string Password { get; set; } = "test123/";
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587; // use TLS port instead of 465
        public bool UseSsl { get; set; } = true;
        public string DisplayName { get; set; } = "MVC Support";
    }
}
