using Microsoft.AspNetCore.Identity;

namespace Job_Posting_Platform.Models
{
    public class ApplicantProfile
    {

        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public string Education { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;

        public string LinkedInUrl { get; set; } = string.Empty;
        public string PortfolioUrl { get; set; } = string.Empty;


        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public List<JobApplication> JobApplications { get; set; }
    }
}
