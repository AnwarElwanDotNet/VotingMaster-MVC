using Microsoft.AspNetCore.Mvc;
using VoteMaster;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class JobController : Controller
    {

        ClsJobs clsJobs = new ClsJobs();
        // GET: JobController
        public ActionResult List()
        {
            return View(clsJobs.GetAllJobs());
        }

        public ActionResult Edit(int? id)
        {
            var Jobs = new JobModel();

            if (id != null)
            {
                Jobs = clsJobs.editJobById(id);
            }
            return View(Jobs);
        }

        public ActionResult Save(JobModel job)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", job);
            }
            clsJobs.SaveJob(job);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            clsJobs.DeleteJob(id);
            return RedirectToAction("List");
        }
    }
}
