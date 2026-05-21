using GraduateJobApp.Models;
using System.Linq;
using System.Web.Mvc;

namespace GraduateJobApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Index
        public ActionResult Index()
        {
            ViewBag.TotalUsers = db.Users.Count();
            ViewBag.TotalRecruiters = db.Recruiters.Count();
            ViewBag.TotalGraduates = db.GraduateProfiles.Count();
            ViewBag.TotalJobs = db.JobPosts.Count();
            return View();
        }

        // GET: Admin/ManageUsers
        public ActionResult ManageUsers()
        {
            var users = db.Users.ToList();
            return View(users);
        }

        // GET: Admin/ManageRecruiters
        public ActionResult ManageRecruiters()
        {
            var recruiters = db.Recruiters.ToList();
            return View(recruiters);
        }

        // GET: Admin/ManageGraduates
        public ActionResult ManageGraduates()
        {
            var graduates = db.GraduateProfiles.ToList();
            return View(graduates);
        }

        // Subscription Plans
        public ActionResult SubscriptionPlans()
        {
            var plans = db.SubscriptionPlans.ToList();
            return View(plans);
        }

        public ActionResult CreatePlan(int? id)
        {
            var plan = id.HasValue ? db.SubscriptionPlans.Find(id.Value) ?? new SubscriptionPlan() : new SubscriptionPlan();
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePlan(SubscriptionPlan plan)
        {
            if (ModelState.IsValid)
            {
                db.SubscriptionPlans.Add(plan);
                db.SaveChanges();
                TempData["Success"] = "Plan created successfully!";
                return RedirectToAction("SubscriptionPlans");
            }
            return View(plan);
        }

        public ActionResult EditPlan(int id)
        {
            var plan = db.SubscriptionPlans.Find(id);
            if (plan == null) return HttpNotFound();
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPlan(SubscriptionPlan plan)
        {
            if (ModelState.IsValid)
            {
                db.Entry(plan).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Plan updated successfully!";
                return RedirectToAction("SubscriptionPlans");
            }
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePlan(int id)
        {
            var plan = db.SubscriptionPlans.Find(id);
            if (plan != null)
            {
                db.SubscriptionPlans.Remove(plan);
                db.SaveChanges();
                TempData["Success"] = "Plan deleted successfully!";
            }
            return RedirectToAction("SubscriptionPlans");
        }
    }
}
