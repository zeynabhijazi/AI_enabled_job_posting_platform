namespace Job_Posting_Platform.Models
{
    public class JobsViewModel
    {
        public List<JobPost> FeaturedJobs { get; set; }
        public List<JobPost> RegularJobs { get; set; }

        public Dictionary<int, int> ApplicantCounts { get; set; } = new();

        public List<int> SavedJobIds { get; set; } = new();

    }
}
