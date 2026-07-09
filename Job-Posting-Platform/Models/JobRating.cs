using Microsoft.AspNetCore.Identity;

namespace Job_Posting_Platform.Models
{
    public class JobRating
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int JobPostId { get; set; }
        public int Rating { get; set; }

        public IdentityUser User { get; set; }
        public JobPost JobPost { get; set; }
    }

}
