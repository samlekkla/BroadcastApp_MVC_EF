using Broadcast_Socialmedia.Models;
using Microsoft.CodeAnalysis.Operations;

namespace Broadcast_Socialmedia.ViewModels
{
    public class UsersShowUserViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Broadcast> Broadcasts { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
    }
}
