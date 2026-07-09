using Job_Posting_Platform.Data;
using Job_Posting_Platform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Job_Posting_Platform.Controllers
{
    public class JobApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        
        
        public JobApplicationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: JobApplications

        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var applications = await _context.JobApplications
                .Include(j => j.ApplicantProfile)
                .Include(j => j.JobPost)
                .Where(j => j.ApplicantProfile.UserId == userId)
                .ToListAsync();

            return View(applications);
        }


        // GET: JobApplications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobApplication = await _context.JobApplications
                .Include(j => j.ApplicantProfile)
                .Include(j => j.JobPost)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jobApplication == null)
            {
                return NotFound();
            }

            return View(jobApplication);
        }

        // GET: JobApplications/Create
        [Authorize(Roles = "Applicant")]
        public IActionResult Create()
        {
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id");
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Id");
            return View();
        }

        // POST: JobApplications/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Create([Bind("Id,AppliedAt,Status,JobPostId,ApplicantProfileId")] JobApplication jobApplication)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jobApplication);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id", jobApplication.ApplicantProfileId);
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Id", jobApplication.JobPostId);
            return View(jobApplication);
        }

        // GET: JobApplications/Edit/5
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobApplication = await _context.JobApplications.FindAsync(id);
            if (jobApplication == null)
            {
                return NotFound();
            }
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id", jobApplication.ApplicantProfileId);
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Id", jobApplication.JobPostId);
            return View(jobApplication);
        }

        // POST: JobApplications/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AppliedAt,Status,JobPostId,ApplicantProfileId")] JobApplication jobApplication)
        {
            if (id != jobApplication.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jobApplication);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobApplicationExists(jobApplication.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id", jobApplication.ApplicantProfileId);
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Id", jobApplication.JobPostId);
            return View(jobApplication);
        }

        // GET: JobApplications/Delete/5
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jobApplication = await _context.JobApplications
                .Include(j => j.ApplicantProfile)
                .Include(j => j.JobPost)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jobApplication == null)
            {
                return NotFound();
            }

            return View(jobApplication);
        }

        // POST: JobApplications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobApplication = await _context.JobApplications.FindAsync(id);
            if (jobApplication != null)
            {
                _context.JobApplications.Remove(jobApplication);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JobApplicationExists(int id)
        {
            return _context.JobApplications.Any(e => e.Id == id);
        }

        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Apply(int jobPostId)
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.ApplicantProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (profile == null)
                return RedirectToAction("Create", "ApplicantProfiles");

            bool alreadyApplied = await _context.JobApplications
                .AnyAsync(a => a.JobPostId == jobPostId && a.ApplicantProfileId == profile.Id);

            if (alreadyApplied)
            {
                TempData["Message"] = "You already applied!";
                return RedirectToAction("Index", "Home");
            }

            var application = new JobApplication
            {
                JobPostId = jobPostId,
                ApplicantProfileId = profile.Id,
                Status = Status.Pending
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Application submitted!";
            return RedirectToAction("Index", "Home");
        }
    }
}
