using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Broadcast_Socialmedia.ViewModels
{
    public class HomeBroadcastViewModel
    {
        [Required(ErrorMessage = "Broadcast message cannot be empty.")]
        [StringLength(500, ErrorMessage = "Broadcast message cannot exceed 500 characters.")]
        [MinLength(1, ErrorMessage = "Broadcast message cannot be empty.")]
        public string Message { get; set; }
        
        public IFormFile? BroadcastImage { get; set; }
    }
}
