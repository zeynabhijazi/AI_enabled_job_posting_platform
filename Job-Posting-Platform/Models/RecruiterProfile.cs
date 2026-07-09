using Microsoft.AspNetCore.Identity;

namespace Job_Posting_Platform.Models
{
    public class RecruiterProfile
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;


        public string CompanyName { get; set; } = string.Empty;
        public string CompanyWebsite { get; set; } = string.Empty;
        public string CompanyDescription { get; set; } = string.Empty;



        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public List<JobPost> JobPosts { get; set; }
        public ICollection<PremiumMembership> Memberships { get; set; }

    }
}
