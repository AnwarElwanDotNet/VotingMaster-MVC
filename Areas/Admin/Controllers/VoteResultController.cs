using Microsoft.AspNetCore.Mvc;
using VoteMaster;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class VoteResultController : Controller
    {
        ClsVoteResult clsVoteResult = new ClsVoteResult();
        // GET: VoteResultController
        public ActionResult List()
        {
            return View(clsVoteResult.GetAllVotingResult());
        }

        public ActionResult Edit(int? id)
        {
            var VoteResult = new VoteResultModel();
            VotingContext votingContext = new VotingContext();
            if (id != null)
            {
                VoteResult = clsVoteResult.EditById(id);
            }
            ViewBag.listJobs = votingContext.TbJobs.ToList();
            ViewBag.listExperienceLevel = votingContext.TbExperienceLevels.ToList();
            ViewBag.listCountry = votingContext.TbCountries.ToList();
            ViewBag.listVoteOption = votingContext.TbVoteOptions.ToList();
            return View(VoteResult);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Save(VoteResultModel voteResultModel)
        {
            VotingContext votingContext = new VotingContext();
            if (!ModelState.IsValid)
            {
                ViewBag.listJobs = votingContext.TbJobs.ToList();
                ViewBag.listExperienceLevel = votingContext.TbExperienceLevels.ToList();
                ViewBag.listCountry = votingContext.TbCountries.ToList();
                ViewBag.listVoteOption = votingContext.TbVoteOptions.ToList();
                return View("Edit");
            }
            clsVoteResult.Save(voteResultModel);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            clsVoteResult.Delete(id);
            return RedirectToAction("List");
        }

    }
}
