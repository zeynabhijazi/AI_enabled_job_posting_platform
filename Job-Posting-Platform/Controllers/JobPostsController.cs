using Job_Posting_Platform.Data;
using Job_Posting_Platform.Models;
using Job_Posting_Platform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net.Mail;



namespace Job_Posting_Platform.Controllers

{
    public class JobPostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AiService _aiService;
        private readonly EmailSettings _emailSettings;


        public JobPostsController(ApplicationDbContext context, UserManager<IdentityUser> userManager, AiService aiService, IOptions<EmailSettings> emailSettings)
        {
            _context = context;
            _userManager = userManager;
            _aiService = aiService;
            _emailSettings = emailSettings.Value;
        }

        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var applicationDbContext = _context.JobPosts
                .Include(j => j.RecruiterProfile)
                .Where(j => j.RecruiterProfile.UserId == userId);

            return View(await applicationDbContext.ToListAsync());
        }



        // GET: JobPosts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.JobPosts
                .Include(j => j.RecruiterProfile)
                .Include(j => j.Ratings)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                return NotFound();

            bool alreadyApplied = false;

            if (User.IsInRole("Applicant"))
            {
                var userId = _userManager.GetUserId(User);

                var profile = await _context.ApplicantProfiles
                    .FirstOrDefaultAsync(a => a.UserId == userId);

                if (profile != null)
                {
                    alreadyApplied = await _context.JobApplications
                        .AnyAsync(a => a.JobPostId == id && a.ApplicantProfileId == profile.Id);
                }
            }

            ViewBag.AlreadyApplied = alreadyApplied;

            return View(job);
        }



        // GET: JobPosts/Create
        [Authorize(Roles = "Recruiter")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: JobPosts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> Create(JobPost jobPost)
        {
            var userId = _userManager.GetUserId(User);

            var recruiterProfile = await _context.RecruiterProfiles
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (recruiterProfile == null)
            {
                return RedirectToAction("Create", "RecruiterProfiles");
            }

            jobPost.RecruiterProfileId = recruiterProfile.Id;
            jobPost.PostedAt = DateTime.Now;

            _context.Add(jobPost);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        // GET: JobPosts/Edit/5
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost == null)
                return NotFound();

            return View(jobPost);
        }


        // POST: JobPosts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]

        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Requirements,Location,PostedAt,JobType,JobMode,RecruiterProfileId")] JobPost jobPost)
        {
            var existing = await _context.JobPosts.FindAsync(id);
            if (id != jobPost.Id || existing == null)
                return NotFound();

            try
            {
                existing.Title = jobPost.Title;
                existing.Description = jobPost.Description;
                existing.Requirements = jobPost.Requirements;
                existing.Location = jobPost.Location;
                existing.JobType = jobPost.JobType;
                existing.JobMode = jobPost.JobMode;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!JobPostExists(jobPost.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }



        // DELETE
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var jobPost = await _context.JobPosts
                .Include(j => j.RecruiterProfile)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobPost == null)
                return NotFound();

            return View(jobPost);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobPost = await _context.JobPosts.FindAsync(id);
            if (jobPost != null)
                _context.JobPosts.Remove(jobPost);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private bool JobPostExists(int id)
        {
            return _context.JobPosts.Any(e => e.Id == id);
        }



        // For recruiters to view applicants
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> Applicants(int id)
        {
            var job = await _context.JobPosts.FindAsync(id);
            if (job == null) return NotFound();

            var applications = await _context.JobApplications
                .Include(a => a.ApplicantProfile)
                .Where(a => a.JobPostId == id)
                .ToListAsync();

            ViewBag.JobTitle = job.Title;

            return View(applications);
        }


        [HttpPost]

        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> UpdateStatus(int id, Status status)
        {
            var application = await _context.JobApplications
                .Include(a => a.ApplicantProfile)
                .ThenInclude(p => p.User)
                .Include(a => a.JobPost) // REQUIRED for job title
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
                return Json(new { success = false, message = "Application not found" });

            if (application.ApplicantProfile == null)
                return Json(new { success = false, message = "Applicant profile missing" });

            if (application.ApplicantProfile.User == null)
                return Json(new { success = false, message = "Applicant user account missing" });

            application.Status = status;
            await _context.SaveChangesAsync();

            // Send email only for Accepted / Rejected
            if (status == Status.Accepted || status == Status.Rejected)
            {
                try
                {
                    string toEmail = application.ApplicantProfile.User.Email;
                    string applicantName = application.ApplicantProfile.FullName;
                    string jobTitle = application.JobPost.Title;

                    string subject = status == Status.Accepted
                        ? "Application Accepted"
                        : "Application Update";

                    string body = status == Status.Accepted
                        ? $"Hello {applicantName},\n\nCongratulations! Your application for \"{jobTitle}\" was accepted.\n Please wait for another email with more information from the recruiter."
                        : $"Hello {applicantName},\n\nWe regret to inform you that your application for \"{jobTitle}\" was rejected.";

                    await SendEmailAsync(toEmail, subject, body);
                }
                catch
                {
                    return Json(new { success = true, message = "Status updated, but failed to send email." });
                }
            }

            return Json(new { success = true, message = "Status updated successfully!" });
        }


        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using var smtp = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
            {
                EnableSsl = _emailSettings.EnableSsl,
                Credentials = new System.Net.NetworkCredential(
                    _emailSettings.Username,
                    _emailSettings.Password
                )
            };

            var mail = new MailMessage(_emailSettings.From, toEmail, subject, body);

            await smtp.SendMailAsync(mail);
        }





        [HttpPost]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> EnhanceDescription([FromBody] AiRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Text))
                return BadRequest("Invalid input");

            var enhanced = await _aiService.EnhanceAsync(req.Text);

            return Json(new { enhancedText = enhanced });
        }

        public class AiRequest
        {
            public string Text { get; set; }
        }



        // ⭐ RATING SYSTEM ⭐
        [HttpPost]
        [Authorize(Roles = "Applicant")]

        public async Task<IActionResult> Rate(int jobId, int rating)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { error = "not_authenticated" });

            var userId = _userManager.GetUserId(User);

            var existing = await _context.JobRatings
                .FirstOrDefaultAsync(r => r.UserId == userId && r.JobPostId == jobId);

            // Cancel rating if clicked again
            if (existing != null && existing.Rating == rating)
            {
                _context.JobRatings.Remove(existing);
                await _context.SaveChangesAsync();

                double avg = await _context.JobRatings
                    .Where(r => r.JobPostId == jobId)
                    .AverageAsync(r => (double?)r.Rating) ?? 0;

                return Json(new { cancelled = true, average = avg });
            }

            // Update or add
            if (existing != null)
                existing.Rating = rating;
            else
                _context.JobRatings.Add(new JobRating { JobPostId = jobId, UserId = userId, Rating = rating });

            await _context.SaveChangesAsync();

            double newAvg = await _context.JobRatings
                .Where(r => r.JobPostId == jobId)
                .AverageAsync(r => r.Rating);

            return Json(new { cancelled = false, average = newAvg });
        }

        [HttpGet]
        public async Task<IActionResult> GetRating(int jobId)
        {
            try
            {
                // Method 1: Direct query to JobRatings table (more reliable)
                var ratings = await _context.JobRatings
                    .Where(r => r.JobPostId == jobId)
                    .ToListAsync();

                double avg = ratings.Any() ? ratings.Average(r => r.Rating) : 0;
                int count = ratings.Count;

                string userId = _userManager.GetUserId(User);
                int userRating = 0;

                if (!string.IsNullOrEmpty(userId))
                {
                    var userRatingObj = ratings.FirstOrDefault(r => r.UserId == userId);
                    if (userRatingObj != null) userRating = userRatingObj.Rating;
                }

                return Json(new
                {
                    average = Math.Round(avg, 1),
                    count = count,
                    userRating = userRating
                });
            }
            catch (Exception ex)
            {
                return Json(new { average = 0, count = 0, userRating = 0 });
            }
        }

    }
}
