using Microsoft.AspNetCore.Mvc;
using VoteMaster;
namespace MyApp.Namespace
{
    [Area("Admin")]
    public class VoteController : Controller
    {
        ClsVoting clsVoting = new ClsVoting();
        // GET: VoteController
        public ActionResult Index()
        {
            return View(clsVoting.GetAllVotes());
        }

        public ActionResult Edit(int? id)
        {
            var voting = new VoteModel();
            if (id != null)
            {
                voting = clsVoting.GetVotesById(id);
            }
            return View(voting);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Save(VoteModel voting)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", voting);
            }
            clsVoting.Save(voting);

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            clsVoting.Delete(id);
            return RedirectToAction("Index");
        }


    }
}
