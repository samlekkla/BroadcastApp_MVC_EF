namespace Broadcast_Socialmedia.Models
{
    public class Broadcast
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string? BroadcastImagePath { get; set; }
        public ApplicationUser User { get; set; }
        public DateTime Published { get; set; } = DateTime.Now;
        public ICollection<ApplicationUser> LikedBy { get; set; } = new List<ApplicationUser>();
    }
}
