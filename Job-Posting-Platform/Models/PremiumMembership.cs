using System.ComponentModel.DataAnnotations.Schema;

namespace Job_Posting_Platform.Models
{
    public class PremiumMembership
    {
        public int Id { get; set; }

        public int RecruiterProfileId { get; set; }
        public RecruiterProfile RecruiterProfile { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [NotMapped]
        public bool IsActive => DateTime.UtcNow >= StartDate && DateTime.UtcNow <= EndDate;
    }
}
