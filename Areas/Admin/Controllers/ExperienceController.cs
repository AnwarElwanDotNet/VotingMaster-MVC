using Microsoft.AspNetCore.Mvc;
using VoteMaster;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class ExperienceController : Controller
    {
        ClsExperience clsExperience = new ClsExperience();
        // GET: ExperienceController
        public ActionResult List()
        {
            return View(clsExperience.GetAllExperience());
        }

        public ActionResult Edit(int? id)
        {
            var Experience = new ExperienceLevelModel();
            if (id != null)
            {
                Experience = clsExperience.editExperienceById(id);
            }
            return View(Experience);
        }

        public ActionResult Save(ExperienceLevelModel experienceLevelModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", experienceLevelModel);
            }
            clsExperience.Save(experienceLevelModel);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            clsExperience.Delete(id);
            return RedirectToAction("List");
        }

    }
}
