using Broadcast_Socialmedia.Data;
using Broadcast_Socialmedia.Models;
using Broadcast_Socialmedia.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Broadcast_Socialmedia.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(
            ILogger<HomeController> logger,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext,
            IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _userManager = userManager;
            _dbContext = dbContext;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            // Kontrollera om användaren är inloggad
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                // Om ej inloggad, skicka till login
                return Redirect("/Identity/Account/Login");
            }

            // Get broadcasts from users the current user is following
            var followedBroadcasts = await _dbContext.Users
                .Where(u => u.Id == user.Id)
                .SelectMany(u => u.ListeningTo)
                .SelectMany(u => u.Broadcasts)
                .Include(b => b.User)
                .Include(b => b.LikedBy)
                .ToListAsync();

            // Get the user's own broadcasts
            var ownBroadcasts = await _dbContext.Broadcasts
                .Where(b => b.User.Id == user.Id)
                .Include(b => b.User)
                .Include(b => b.LikedBy)
                .ToListAsync();

            // Combine both lists and order by published date
            var allBroadcasts = followedBroadcasts
                .Concat(ownBroadcasts)
                .OrderByDescending(b => b.Published)
                .ToList();

            var viewModel = new HomeIndexViewModel()
            {
                Broadcasts = allBroadcasts,
                CurrentUserId = user.Id
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Broadcast(HomeBroadcastViewModel viewModel)
        {
            // Check if user is authenticated
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["BroadcastError"] = "You must be logged in to post a broadcast.";
                return Redirect("/Identity/Account/Login");
            }

            // Validate model state
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                
                TempData["BroadcastError"] = string.Join(" ", errors);
                return RedirectToAction("Index");
            }

            // Additional validation for empty/whitespace message
            if (string.IsNullOrWhiteSpace(viewModel.Message))
            {
                TempData["BroadcastError"] = "Broadcast message cannot be empty or contain only whitespace.";
                return RedirectToAction("Index");
            }

            var broadcast = new Broadcast()
            {
                Message = viewModel.Message.Trim(), // Trim whitespace
                User = user
            };

            // Handle broadcast image upload
            if (viewModel.BroadcastImage != null && viewModel.BroadcastImage.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(viewModel.BroadcastImage.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    TempData["BroadcastError"] = "Only image files (.jpg, .jpeg, .png, .gif) are allowed.";
                    return RedirectToAction("Index");
                }

                // Validate file size (max 5MB)
                if (viewModel.BroadcastImage.Length > 5 * 1024 * 1024)
                {
                    TempData["BroadcastError"] = "File size must be less than 5MB.";
                    return RedirectToAction("Index");
                }

                try
                {
                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "broadcasts");
                    
                    // Ensure directory exists
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    // Save file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.BroadcastImage.CopyToAsync(fileStream);
                    }

                    // Store relative path in database
                    broadcast.BroadcastImagePath = $"/uploads/broadcasts/{fileName}";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading broadcast image");
                    TempData["BroadcastError"] = "An error occurred while uploading the image. Please try again.";
                    return RedirectToAction("Index");
                }
            }

            try
            {
                _dbContext.Broadcasts.Add(broadcast);
                await _dbContext.SaveChangesAsync();
                
                TempData["BroadcastSuccess"] = "Your broadcast was posted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving broadcast");
                TempData["BroadcastError"] = "An error occurred while posting your broadcast. Please try again.";
            }

            return Redirect("/");
        }

        [HttpPost, Route("/Broadcast/Like")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(BroadcastLikeViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            var broadcast = await _dbContext.Broadcasts
                .Include(b => b.LikedBy)
                .FirstOrDefaultAsync(b => b.Id == viewModel.BroadcastId);

            if (broadcast != null)
            {
                // Check if user hasn't already liked this broadcast
                if (!broadcast.LikedBy.Any(u => u.Id == user.Id))
                {
                    broadcast.LikedBy.Add(user);
                    await _dbContext.SaveChangesAsync();
                }
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        [HttpPost, Route("/Broadcast/Unlike")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlike(BroadcastUnlikeViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            var broadcast = await _dbContext.Broadcasts
                .Include(b => b.LikedBy)
                .FirstOrDefaultAsync(b => b.Id == viewModel.BroadcastId);

            if (broadcast != null)
            {
                var userToRemove = broadcast.LikedBy.FirstOrDefault(u => u.Id == user.Id);
                if (userToRemove != null)
                {
                    broadcast.LikedBy.Remove(userToRemove);
                    await _dbContext.SaveChangesAsync();
                }
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/");
        }

        [Route("/Featured")]
        public async Task<IActionResult> Featured()
        {
            var user = await _userManager.GetUserAsync(User);
            
            // Get top 10 broadcasts ordered by like count
            var topBroadcasts = await _dbContext.Broadcasts
                .Include(b => b.User)
                .Include(b => b.LikedBy)
                .OrderByDescending(b => b.LikedBy.Count)
                .ThenByDescending(b => b.Published)
                .Take(10)
                .ToListAsync();

            var viewModel = new FeaturedIndexViewModel()
            {
                TopBroadcasts = topBroadcasts,
                CurrentUserId = user?.Id
            };

            return View(viewModel);
        }
    }
}
