using Broadcast_Socialmedia.Data;
using Broadcast_Socialmedia.Models;
using Broadcast_Socialmedia.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Broadcast_Socialmedia.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(ApplicationDbContext dbcontext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbcontext;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(UsersIndexViewModel viewModel)
        {
            if (viewModel.Search != null)
            {
                var users = await _dbContext.Users
                .Where(u => u.Name.Contains(viewModel.Search))
                .ToListAsync();
                viewModel.Result = users;
            }

            return View(viewModel);
        }

        [Route("/Users/{id}")]
        public async Task<IActionResult> ShowUser(string id)
        {
            var broadcast = await _dbContext.Broadcasts
                .Where(b => b.User.Id == id)
                .Include(b => b.LikedBy)
                .OrderByDescending(b => b.Published)
                .ToListAsync();
            
            var user = await _dbContext.Users
                .Include(u => u.Followers)
                .Include(u => u.ListeningTo)
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync();

            var viewModel = new UsersShowUserViewModel()
            {
                Broadcasts = broadcast,
                User = user,
                FollowersCount = user?.Followers?.Count ?? 0,
                FollowingCount = user?.ListeningTo?.Count ?? 0
            };

            return View(viewModel);
        }

        [HttpPost, Route("/Users/Listen")]
        public async Task<IActionResult> ListenToUser(UsersListenToUserViewModel viewModel)
        {
            var loggedInUser = await _dbContext.Users
                .Include(u => u.ListeningTo)
                .FirstOrDefaultAsync(u => u.Id == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            
            var userToListenTo = await _dbContext.Users.Where(u => u.Id == viewModel.UserId)
                .FirstOrDefaultAsync();

            if (loggedInUser != null && userToListenTo != null)
            {
                loggedInUser.ListeningTo.Add(userToListenTo);
                await _dbContext.SaveChangesAsync();
            }

            return Redirect($"/Users/{viewModel.UserId}");
        }

        [HttpPost, Route("/Users/Unlisten")]
        public async Task<IActionResult> UnlistenToUser(UsersUnlistenToUserViewModel viewModel)
        {
            var loggedInUser = await _dbContext.Users
                .Include(u => u.ListeningTo)
                .FirstOrDefaultAsync(u => u.Id == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            
            var userToUnlistenFrom = await _dbContext.Users.Where(u => u.Id == viewModel.UserId)
                .FirstOrDefaultAsync();

            if (loggedInUser != null && userToUnlistenFrom != null)
            {
                loggedInUser.ListeningTo.Remove(userToUnlistenFrom);
                await _dbContext.SaveChangesAsync();
            }

            return Redirect($"/Users/{viewModel.UserId}");
        }

        [Route("/Users/Recommended")]
        public async Task<IActionResult> Recommended()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            // Get the user ID
            var currentUserId = user.Id;

            // Get following IDs using FromSqlRaw with proper parameters
            var followingIdsQuery = _dbContext.Database
                .SqlQueryRaw<string>("SELECT FollowingId FROM UserFollows WHERE FollowerId = @p0", currentUserId);
            
            var followingIds = new List<string>();
            await foreach (var id in followingIdsQuery.AsAsyncEnumerable())
            {
                followingIds.Add(id);
            }

            // Add self to exclude from recommendations
            var excludeIds = followingIds.ToList();
            excludeIds.Add(currentUserId);

            // Get all users not in the exclude list (simple query without Include)
            var allUsers = await _dbContext.Users.ToListAsync();
            var nonFollowedUsers = allUsers.Where(u => !excludeIds.Contains(u.Id)).ToList();

            if (nonFollowedUsers.Any())
            {
                // Get broadcast counts using separate query
                var allBroadcasts = await _dbContext.Broadcasts.ToListAsync();
                var broadcastCountDict = allBroadcasts
                    .GroupBy(b => b.User?.Id)
                    .Where(g => g.Key != null)
                    .ToDictionary(g => g.Key!, g => g.Count());

                // Sort users by broadcast count in memory
                var recommendedUsers = nonFollowedUsers
                    .OrderByDescending(u => broadcastCountDict.ContainsKey(u.Id) ? broadcastCountDict[u.Id] : 0)
                    .ThenBy(u => u.Name)
                    .Take(10)
                    .ToList();

                var viewModel = new RecommendedIndexViewModel()
                {
                    RecommendedUsers = recommendedUsers,
                    CurrentUserId = currentUserId
                };

                return View(viewModel);
            }
            else
            {
                // No users to recommend
                var viewModel = new RecommendedIndexViewModel()
                {
                    RecommendedUsers = new List<ApplicationUser>(),
                    CurrentUserId = currentUserId
                };

                return View(viewModel);
            }
        }
    }
}
