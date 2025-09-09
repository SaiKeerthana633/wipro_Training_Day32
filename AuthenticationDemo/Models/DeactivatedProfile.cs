using AuthenticationDemo.Models;
namespace AuthenticationDemo.Models
{
    public class DeactivatedProfile
    {
        public int Id { get; set; }
        public int ProfileId { get; set; }
        public DateTime DeactivatedOn { get; set; }

        public Profile Profile { get; set; }
        public string Reason { get; set; }
    }
}
