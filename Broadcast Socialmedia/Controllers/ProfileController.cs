using Broadcast_Socialmedia.Data;
using Broadcast_Socialmedia.Models;
using Broadcast_Socialmedia.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Broadcast_Socialmedia.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _dbContext;

        public ProfileController(UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment, ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            // Get user with navigation properties
            var userWithStats = await _dbContext.Users
                .Include(u => u.Followers)
                .Include(u => u.ListeningTo)
                .Include(u => u.Broadcasts)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            var viewModel = new ProfileIndexViewModel()
            {
                Name = user.Name ?? "",
                ProfileImagePath = user.ProfileImagePath,
                FollowersCount = userWithStats?.Followers?.Count ?? 0,
                FollowingCount = userWithStats?.ListeningTo?.Count ?? 0,
                BroadcastsCount = userWithStats?.Broadcasts?.Count ?? 0
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ProfileIndexViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            user.Name = viewModel.Name;

            // Handle profile image upload
            if (viewModel.ProfileImage != null && viewModel.ProfileImage.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(viewModel.ProfileImage.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("ProfileImage", "Only image files (.jpg, .jpeg, .png, .gif) are allowed.");
                    return View("Index", viewModel);
                }

                // Validate file size (max 5MB)
                if (viewModel.ProfileImage.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProfileImage", "File size must be less than 5MB.");
                    return View("Index", viewModel);
                }

                // Delete old profile image if exists
                if (!string.IsNullOrEmpty(user.ProfileImagePath))
                {
                    var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, user.ProfileImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "profiles");
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Save file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.ProfileImage.CopyToAsync(fileStream);
                }

                // Store relative path in database
                user.ProfileImagePath = $"/uploads/profiles/{fileName}";
            }

            await _userManager.UpdateAsync(user);

            return Redirect("/");
        }

    }
}
