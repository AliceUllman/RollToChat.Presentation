using Microsoft.AspNetCore.Identity;

namespace RollToChat.Presentation.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ForumUser : IdentityUser
    {
        public string Bio { get; set; }
        public string ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
