using GraduateJobApp.Models;
using Microsoft.AspNet.Identity;
using System.Linq;
using System.Web.Mvc;

namespace GraduateJobApp.Controllers
{
    [Authorize(Roles = "Recruiter")]
    public class RecruiterController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Recruiter/Dashboard
        public ActionResult Dashboard()
        {
            var recruiterId = db.Recruiters.FirstOrDefault(r => r.UserId == User.Identity.GetUserId())?.Id;
            var jobs = db.JobPosts.Where(j => j.RecruiterId == recruiterId).ToList();
            return View(jobs);
        }

        // Create Job
        public ActionResult CreateJob()
        {
            return View(new JobPost());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateJob(JobPost job)
        {
            if (ModelState.IsValid)
            {
                var recruiterId = db.Recruiters.FirstOrDefault(r => r.UserId == User.Identity.GetUserId())?.Id;
                job.RecruiterId = recruiterId.Value;
                db.JobPosts.Add(job);
                db.SaveChanges();
                TempData["Success"] = "Job posted successfully!";
                return RedirectToAction("Dashboard");
            }
            return View(job);
        }

        // View Applications for a Job
        public ActionResult JobApplications(int jobId)
        {
            var applications = db.JobApplications.Where(a => a.JobPostId == jobId).ToList();
            return View(applications);
        }

        // Update Application Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateApplicationStatus(int applicationId, string status)
        {
            var app = db.JobApplications.Find(applicationId);
            if (app != null)
            {
                app.Status = status;
                db.SaveChanges();
                TempData["Success"] = "Application status updated!";
            }
            return RedirectToAction("JobApplications", new { jobId = app.JobPostId });
        }
    }
}
