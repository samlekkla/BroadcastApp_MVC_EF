using Microsoft.AspNetCore.Identity;

namespace Broadcast_Socialmedia.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Name { get; set; }
        public string? ProfileImagePath { get; set; }
        public ICollection<Broadcast> Broadcasts { get; set; }

        // Users this user is following
        public ICollection<ApplicationUser> ListeningTo { get; set; } = new List<ApplicationUser>();
        
        // Users who follow this user (reverse navigation)
        public ICollection<ApplicationUser> Followers { get; set; } = new List<ApplicationUser>();
    }
}
