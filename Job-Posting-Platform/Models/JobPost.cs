using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Job_Posting_Platform.Models
{
    public class JobPost
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(5000)]
        public string Description { get; set; }

        [StringLength(2000)]
        public string Requirements { get; set; }

        [Required, StringLength(150)] 
        public string Location { get; set; }

        [Required]
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public JobType JobType { get; set; }

        [Required]
        public Mode JobMode { get; set; }

        public int RecruiterProfileId { get; set; }
        public RecruiterProfile RecruiterProfile { get; set; }

        public List<JobApplication> JobApplications { get; set; }
        public List<JobRating> Ratings { get; set; }


        [NotMapped]
        public bool IsPremium { get; set; }
    }


    public enum JobType
    {
        FullTime,
        PartTime,
        Internship,

    }

    public enum Mode
    {
        Remote,
        Hybrid,
        OnSite
    }
}
