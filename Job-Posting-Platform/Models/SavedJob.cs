namespace Job_Posting_Platform.Models
{
    public class SavedJob
    {

        public int Id { get; set; }

        public int ApplicantProfileId { get; set; }
        public ApplicantProfile ApplicantProfile { get; set; }

        public int JobPostId { get; set; }
        public JobPost JobPost { get; set; }
    }
}
