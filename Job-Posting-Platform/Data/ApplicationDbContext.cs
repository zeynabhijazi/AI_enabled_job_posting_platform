using Job_Posting_Platform.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Job_Posting_Platform.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {

        public DbSet<ApplicantProfile> ApplicantProfiles { get; set; }
        public DbSet<RecruiterProfile> RecruiterProfiles { get; set; }
        public DbSet<JobPost> JobPosts { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }

        public DbSet<PremiumMembership> PremiumMemberships { get; set; }

        public DbSet<JobRating> JobRatings { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<JobApplication>()
                .HasOne(j => j.JobPost)
                .WithMany(jp => jp.JobApplications)
                .HasForeignKey(j => j.JobPostId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JobApplication>()
                .HasOne(j => j.ApplicantProfile)
                .WithMany(a => a.JobApplications)
                .HasForeignKey(j => j.ApplicantProfileId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<SavedJob>()
            .HasOne(s => s.JobPost)
            .WithMany()
            .HasForeignKey(s => s.JobPostId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<JobRating>()
            .HasOne(r => r.JobPost)
            .WithMany()
            .HasForeignKey(r => r.JobPostId)
            .OnDelete(DeleteBehavior.Restrict);

        }


    }
}
