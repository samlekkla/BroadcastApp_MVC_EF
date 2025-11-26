using Microsoft.AspNetCore.Http;

namespace Broadcast_Socialmedia.ViewModels
{
    public class ProfileIndexViewModel
    {
        public string Name { get; set; }
        public string? ProfileImagePath { get; set; }
        public IFormFile? ProfileImage { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public int BroadcastsCount { get; set; }
    }
}
