using Job_Posting_Platform.Data;
using Job_Posting_Platform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Job_Posting_Platform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(ILogger<HomeController> logger, UserManager<IdentityUser> userManager, ApplicationDbContext context)
        {
            _context = context; 
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var userId = _userManager.GetUserId(User);
            var savedJobsIds = new List<int>();

            if (User.Identity.IsAuthenticated && User.IsInRole("Recruiter"))
            {
                var profile = await _context.RecruiterProfiles
                    .FirstOrDefaultAsync(r => r.UserId == userId);

                if (profile == null)
                    return RedirectToAction("Create", "RecruiterProfiles");
            }
            else if (User.Identity.IsAuthenticated && User.IsInRole("Applicant"))
            {
                var profile = await _context.ApplicantProfiles
                    .FirstOrDefaultAsync(r => r.UserId == userId);

                if (profile != null)
                {



                    savedJobsIds = await _context.SavedJobs
                        .Where(s => s.ApplicantProfileId == profile.Id)
                        .Select(s => s.JobPostId)
                        .ToListAsync();
                }
                else if (profile == null)
                    return RedirectToAction("Create", "ApplicantProfiles");
            }

            var jobPosts = await _context.JobPosts
                .Include(j => j.RecruiterProfile)
                    .ThenInclude(r => r.Memberships)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();

                jobPosts = jobPosts
                    .Where(j =>
                        (j.Title != null && j.Title.ToLower().Contains(search)) ||
                        (j.Description != null && j.Description.ToLower().Contains(search)) ||
                        (j.Location != null && j.Location.ToLower().Contains(search)) 
                    )
                    .ToList();
            }

            var featured = jobPosts
                .Where(j => j.RecruiterProfile.Memberships != null &&
                            j.RecruiterProfile.Memberships.Any(m => m.IsActive))
                .ToList();

            var normal = jobPosts
                .Where(j => !featured.Contains(j))
                .ToList();

            var applicantCounts = await _context.JobApplications
                                            .GroupBy(a => a.JobPostId)
                                            .ToDictionaryAsync(g => g.Key, g => g.Count());

            var viewModel = new JobsViewModel
            {
                FeaturedJobs = featured,
                RegularJobs = normal,
                ApplicantCounts = applicantCounts,
                SavedJobIds = savedJobsIds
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

        [HttpGet]
        public IActionResult KeepAlive()
        {
            return Ok(); 
        }

    }
}
