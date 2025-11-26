using Broadcast_Socialmedia.Models;

namespace Broadcast_Socialmedia.ViewModels
{
    public class FeaturedIndexViewModel
    {
        public List<Broadcast> TopBroadcasts { get; set; }
        public string? CurrentUserId { get; set; }
    }
}
