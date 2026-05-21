using System;
using System.Collections.Generic;

namespace GraduateJobApp.Models
{
    public class Recruiter
    {
        public int Id { get; set; }
        public string UserId { get; set; }                // Linked to ApplicationUser (Identity)
        public virtual ApplicationUser User { get; set; }

        public string CompanyName { get; set; }
        public string Phone { get; set; }
        public DateTime? SubscriptionExpiry { get; set; }
        public int? CurrentPlanId { get; set; }
        public virtual SubscriptionPlan CurrentPlan { get; set; }
        public bool HasPaid { get; set; } = false;

        public virtual ICollection<JobPost> JobPosts { get; set; }
    }

    public class Graduate
    {
        public int Id { get; set; }
        public string UserId { get; set; }                  // Linked to ApplicationUser
        public virtual ApplicationUser User { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Education { get; set; }               // e.g., "BSc Computer Science, 2023"
        public string Skills { get; set; }                  // Comma-separated: "C#, SQL, Problem-solving"

        // CV management
        public virtual ICollection<CV> CVs { get; set; }    // A graduate may upload multiple CVs
        public virtual ICollection<JobApplication> Applications { get; set; }
    }

    public class CV
    {
        public int Id { get; set; }
        public int GraduateId { get; set; }
        public virtual Graduate Graduate { get; set; }

        public string FileName { get; set; }                // e.g., "JohnDoe_CV.pdf"
        public string FileUrl { get; set; }                 // Path in storage
        public DateTime UploadedAt { get; set; } = DateTime.Now;
        public bool IsDefault { get; set; } = false;        // Allow setting a main CV
    }

    public class JobPost
    {
        public int Id { get; set; }
        public int RecruiterId { get; set; }
        public virtual Recruiter Recruiter { get; set; }

        public string JobTitle { get; set; }
        public string Description { get; set; }
        public string Requirements { get; set; }
        public string Location { get; set; }
        public decimal? Salary { get; set; }
        public string JobType { get; set; } // Internship, Graduate Program, Full-time
        public DateTime ClosingDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<JobApplication> Applications { get; set; }
    }

    public class JobApplication
    {
        public int Id { get; set; }
        public int JobPostId { get; set; }
        public virtual JobPost JobPost { get; set; }

        public int GraduateId { get; set; }
        public virtual Graduate Graduate { get; set; }

        public int? CVId { get; set; }                      // Attach a specific CV to an application
        public virtual CV CV { get; set; }

        public string Status { get; set; } = "Applied";     // Applied, Under Review, Shortlisted, Hired, Rejected
        public DateTime AppliedAt { get; set; } = DateTime.Now;
    }

    public class Payment
    {
        public int Id { get; set; }
        public int RecruiterId { get; set; }
        public virtual Recruiter Recruiter { get; set; }

        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string TransactionId { get; set; }
        public bool IsSuccessful { get; set; }
        public string PlanType { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class SubscriptionPlan
    {
        public int Id { get; set; }
        public string Name { get; set; }          // "Monthly", "3 Months", etc.
        public decimal Price { get; set; }        // Cost of the plan
        public int DurationInDays { get; set; }   // Duration of the plan
        public string Benefits { get; set; }      // Comma-separated list or HTML
    }
}
