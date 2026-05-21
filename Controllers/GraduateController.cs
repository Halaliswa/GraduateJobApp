using GraduateJobApp.Models;
using Microsoft.AspNet.Identity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GraduateJobApp.Controllers
{
    [Authorize(Roles = "Graduate")]
    public class GraduateController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Graduate/Profile  
        public new ActionResult Profile()
        {
            var graduate = db.GraduateProfiles.FirstOrDefault(g => g.UserId == User.Identity.GetUserId());
            return View(graduate);
        }

        // Edit Profile  
        public ActionResult EditProfile()
        {
            var graduate = db.GraduateProfiles.FirstOrDefault(g => g.UserId == User.Identity.GetUserId());
            return View(graduate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(Graduate model)
        {
            if (ModelState.IsValid)
            {
                var grad = db.GraduateProfiles.Find(model.Id);
                if (grad != null)
                {
                    grad.FullName = model.FullName;
                    grad.Phone = model.Phone;
                    grad.Education = model.Education;
                    grad.Skills = model.Skills;
                    db.SaveChanges();
                    TempData["Success"] = "Profile updated successfully!";
                }
                return RedirectToAction("Profile");
            }
            return View(model);
        }

        // Apply for Job  
        public ActionResult ApplyJob(int jobId)
        {
            var graduateId = db.GraduateProfiles.FirstOrDefault(g => g.UserId == User.Identity.GetUserId())?.Id;
            var existingApplication = db.JobApplications.FirstOrDefault(a => a.JobPostId == jobId && a.GraduateId == graduateId);
            if (existingApplication == null)
            {
                db.JobApplications.Add(new JobApplication
                {
                    GraduateId = graduateId.Value,
                    JobPostId = jobId,
                    Status = "Applied"
                });
                db.SaveChanges();
                TempData["Success"] = "Job application submitted!";
            }
            else
            {
                TempData["Warning"] = "You have already applied for this job.";
            }
            return RedirectToAction("Profile");
        }

        // Upload CV (after profile created)  
        public ActionResult UploadCV()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadCV(HttpPostedFileBase CV)
        {
            if (CV != null && CV.ContentLength > 0)
            {
                var graduate = db.GraduateProfiles.FirstOrDefault(g => g.UserId == User.Identity.GetUserId());
                string fileName = System.IO.Path.GetFileName(CV.FileName);
                string path = Server.MapPath("~/Uploads/CVs/" + fileName);
                CV.SaveAs(path);

                db.CVs.Add(new CV
                {
                    GraduateId = graduate.Id,
                    FileName = fileName,
                    FileUrl = "/Uploads/CVs/" + fileName
                });
                db.SaveChanges();

                TempData["Success"] = "CV uploaded successfully!";
                return RedirectToAction("Profile");
            }

            TempData["Error"] = "Please select a file to upload.";
            return View();
        }
    }
}
