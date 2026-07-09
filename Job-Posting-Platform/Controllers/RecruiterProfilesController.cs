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

    [Authorize(Roles = "Recruiter")]
    public class RecruiterProfilesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RecruiterProfilesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: RecruiterProfiles
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Details));
        }

        // GET: RecruiterProfiles/Details/5
        public async Task<IActionResult> Details()
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.RecruiterProfiles
                .Include(r => r.Memberships)  
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (profile == null)
                return NotFound();

            return View(profile);
        }


        // GET: RecruiterProfiles/Create
        public IActionResult Create()
        {
            //ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        // POST: RecruiterProfiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecruiterProfile recruiterProfile)
        {
            var userId = _userManager.GetUserId(User);

            recruiterProfile.UserId = userId;


            
            _context.Add(recruiterProfile);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "JobPosts");
            
        }


        // GET: RecruiterProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recruiterProfile = await _context.RecruiterProfiles.FindAsync(id);
            if (recruiterProfile == null)
            {
                return NotFound();
            }
            //ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", recruiterProfile.UserId);
            return View(recruiterProfile);
        }

        // POST: RecruiterProfiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RecruiterProfile recruiterProfile)
        {
            if (id != recruiterProfile.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);

            recruiterProfile.UserId = userId;
            try
            {
                    _context.Update(recruiterProfile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecruiterProfileExists(recruiterProfile.Id))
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

        // GET: RecruiterProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recruiterProfile = await _context.RecruiterProfiles
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recruiterProfile == null)
            {
                return NotFound();
            }

            return View(recruiterProfile);
        }

        // POST: RecruiterProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recruiterProfile = await _context.RecruiterProfiles.FindAsync(id);
            if (recruiterProfile != null)
            {
                _context.RecruiterProfiles.Remove(recruiterProfile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecruiterProfileExists(int id)
        {
            return _context.RecruiterProfiles.Any(e => e.Id == id);
        }
    }
}
