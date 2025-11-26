using Broadcast_Socialmedia.Models;

namespace Broadcast_Socialmedia.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Broadcast> Broadcasts { get; set; }
        public string? CurrentUserId { get; set; }
    }
}
