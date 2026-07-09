namespace Job_Posting_Platform.Models
{
    public class JobApplication
    {

        public int Id { get; set; }
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public Status Status { get; set; }

        public int JobPostId { get; set; }
        public JobPost JobPost { get; set; }

        public int ApplicantProfileId { get; set; }
        public ApplicantProfile ApplicantProfile { get; set; }
    }

    public enum Status
    {
        Pending,
        Accepted,
        Rejected
    }
}
