using Broadcast_Socialmedia.Models;

namespace Broadcast_Socialmedia.ViewModels
{
    public class RecommendedIndexViewModel
    {
        public List<ApplicationUser> RecommendedUsers { get; set; }
        public string? CurrentUserId { get; set; }
    }
}
