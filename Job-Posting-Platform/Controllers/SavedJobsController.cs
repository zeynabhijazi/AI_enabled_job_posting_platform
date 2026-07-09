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
    [Authorize(Roles = "Applicant")]
    public class SavedJobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public SavedJobsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: SavedJobs
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var profile = await _context.ApplicantProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            var savedJobs = await _context.SavedJobs
                .Where(s => s.ApplicantProfileId == profile.Id)
                .Include(s => s.JobPost)
                .ThenInclude(j => j.RecruiterProfile)
                .ToListAsync();

            return View(savedJobs);
        }


        [HttpPost]
        public async Task<IActionResult> ToggleSave(int jobId)
        {
            var userId = _userManager.GetUserId(User);
            var profile = await _context.ApplicantProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
                return Json(new { error = "no_profile" });

            var existing = await _context.SavedJobs
                .FirstOrDefaultAsync(s => s.JobPostId == jobId && s.ApplicantProfileId == profile.Id);

            if (existing != null)
            {
                _context.SavedJobs.Remove(existing);
                await _context.SaveChangesAsync();
                return Json(new { saved = false });
            }
            else
            {
                var save = new SavedJob
                {
                    JobPostId = jobId,
                    ApplicantProfileId = profile.Id
                };
                _context.SavedJobs.Add(save);
                await _context.SaveChangesAsync();
                return Json(new { saved = true });
            }
        }

        // GET: SavedJobs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var savedJob = await _context.SavedJobs
                .Include(s => s.ApplicantProfile)
                .Include(s => s.JobPost)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (savedJob == null)
            {
                return NotFound();
            }

            return View(savedJob);
        }

        // GET: SavedJobs/Create
        public IActionResult Create()
        {
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id");
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Description");
            return View();
        }

        // POST: SavedJobs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ApplicantProfileId,JobPostId")] SavedJob savedJob)
        {
            if (ModelState.IsValid)
            {
                _context.Add(savedJob);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id", savedJob.ApplicantProfileId);
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Description", savedJob.JobPostId);
            return View(savedJob);
        }

        // GET: SavedJobs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var savedJob = await _context.SavedJobs.FindAsync(id);
            if (savedJob == null)
            {
                return NotFound();
            }
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id", savedJob.ApplicantProfileId);
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Description", savedJob.JobPostId);
            return View(savedJob);
        }

        // POST: SavedJobs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ApplicantProfileId,JobPostId")] SavedJob savedJob)
        {
            if (id != savedJob.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(savedJob);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SavedJobExists(savedJob.Id))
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
            ViewData["ApplicantProfileId"] = new SelectList(_context.ApplicantProfiles, "Id", "Id", savedJob.ApplicantProfileId);
            ViewData["JobPostId"] = new SelectList(_context.JobPosts, "Id", "Description", savedJob.JobPostId);
            return View(savedJob);
        }

        // GET: SavedJobs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var savedJob = await _context.SavedJobs
                .Include(s => s.ApplicantProfile)
                .Include(s => s.JobPost)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (savedJob == null)
            {
                return NotFound();
            }

            return View(savedJob);
        }

        // POST: SavedJobs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var savedJob = await _context.SavedJobs.FindAsync(id);
            if (savedJob != null)
            {
                _context.SavedJobs.Remove(savedJob);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SavedJobExists(int id)
        {
            return _context.SavedJobs.Any(e => e.Id == id);
        }
    }
}
