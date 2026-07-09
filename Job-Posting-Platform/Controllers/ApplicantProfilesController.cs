using DocumentFormat.OpenXml.Packaging;
using Job_Posting_Platform.Data;
using Job_Posting_Platform.Models;
using Job_Posting_Platform.ResumeParser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;



namespace Job_Posting_Platform.Controllers
{
    [Authorize(Roles ="Applicant")]
    public class ApplicantProfilesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IResumeParserService _resumeParser;



        public ApplicantProfilesController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IResumeParserService resumeParser)
        {
            _context = context;
            _userManager = userManager;
            _resumeParser = resumeParser;
        }

        // GET: ApplicantProfiles
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Details));
        }

        // GET: ApplicantProfiles/Details/5
        [Authorize(Roles = "Applicant, Admin")]
        public async Task<IActionResult> Details()
        {
            var userId = _userManager.GetUserId(User);

            var applicantProfile = await _context.ApplicantProfiles
                .FirstOrDefaultAsync(r => r.UserId == userId);
            if (applicantProfile == null)
            {
                return NotFound();
            }

            return View(applicantProfile);
        }

        // GET: ApplicantProfiles/Create

        [Authorize(Roles = "Applicant")]
        public IActionResult Create()
        {

            return View();
        }

        // POST: ApplicantProfiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Create(ApplicantProfile model)
        {
            //if (!ModelState.IsValid)
            //    return View(model);

            // Attach logged-in user to profile
            var userId = _userManager.GetUserId(User);
            model.UserId = userId;

            // Save to DB
            _context.ApplicantProfiles.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }



        // GET: ApplicantProfiles/Edit/5

        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var applicantProfile = await _context.ApplicantProfiles.FindAsync(id);
            if (applicantProfile == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", applicantProfile.UserId);
            return View(applicantProfile);
        }

        // POST: ApplicantProfiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Edit(int id,  ApplicantProfile applicantProfile)
        {
            if (id != applicantProfile.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            applicantProfile.UserId = userId;

            try
            {
                    _context.Update(applicantProfile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApplicantProfileExists(applicantProfile.Id))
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

        // GET: ApplicantProfiles/Delete/5
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var applicantProfile = await _context.ApplicantProfiles
                .Include(a => a.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (applicantProfile == null)
            {
                return NotFound();
            }

            return View(applicantProfile);
        }

        // POST: ApplicantProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var applicantProfile = await _context.ApplicantProfiles.FindAsync(id);
            if (applicantProfile != null)
            {
                _context.ApplicantProfiles.Remove(applicantProfile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ApplicantProfileExists(int id)
        {
            return _context.ApplicantProfiles.Any(e => e.Id == id);
        }


        [HttpPost]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> ParseResume(IFormFile ResumeFile)
        {
            if (ResumeFile == null || ResumeFile.Length == 0)
                return BadRequest("No file uploaded.");

            var parsed = await _resumeParser.ParseAsync(ResumeFile);

            var root = JsonDocument.Parse(parsed.RawJson).RootElement;

            var score = root.TryGetProperty("cvScore", out var scoreProp)
                ? scoreProp.GetInt32()
                : 0;

            var recs = root.TryGetProperty("recommendations", out var recProp)
                ? recProp.EnumerateArray().Select(x => x.GetString()).ToList()
                : new List<string>();

            return Json(new
            {
                fullName = parsed.FullName,
                email = parsed.Email,
                phone = parsed.PhoneNumber,
                linkedIn = parsed.LinkedIn,
                education = parsed.Education,
                skills = parsed.Skills,
                experience = parsed.Experience,

                cvScore = score,
                recommendations = recs
            });
        }



    }
}
