using AuthenticationDemo.Models;
namespace AuthenticationDemo.Models
{
    public class ProfileBadge
    {
        public int Id { get; set; }
        public string BadgeName { get; set; } = string.Empty;

        // Relations
        public int ProfileId { get; set; }
        public Profile Profile { get; set; }
    }
}
