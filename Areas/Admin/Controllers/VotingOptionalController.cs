using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VoteMaster;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class VotingOptionalController : Controller
    {
        ClsVotingOptional clsVotingOptional = new ClsVotingOptional();
        // GET: VotingOptionalController
        public ActionResult List()
        {

            return View(clsVotingOptional.GetAllVotingOptional());
        }

        public ActionResult Edit(int? id)
        {
            var voteOptional = new VoteOptionModel();

            VotingContext Context = new VotingContext();

            if (id != null)
            {
                voteOptional = clsVotingOptional.EditById(id);
            }
            ViewBag.listVoting = Context.TbVote.ToList();
            return View(voteOptional);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(VoteOptionModel voteOptionModel)
        {
            VotingContext Context = new VotingContext();
            if (!ModelState.IsValid)
            {
                ViewBag.listVoting = Context.TbVote.ToList();
                return View("Edit", voteOptionModel);
            }

            clsVotingOptional.Save(voteOptionModel);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            clsVotingOptional.Delete(id);
            return RedirectToAction("List");
        }
    }
}
