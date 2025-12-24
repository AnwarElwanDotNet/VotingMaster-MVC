using Microsoft.EntityFrameworkCore;

namespace VoteMaster;

public class ClsVoteResult
{
    public List<VoteResultModel> GetAllVotingResult()
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var VoteResult = votingContext.TbVoteResults.Include(j => j.TbJob)
            .Include(e => e.TbExperienceLevel).Include(c => c.TbCountry).Include(v => v.TbVoteOption).ToList();
            return VoteResult;
        }
        catch
        {
            return new List<VoteResultModel>();
        }
    }

    public VoteResultModel EditById(int? id)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var VoteResult = votingContext.TbVoteResults.FirstOrDefault(a => a.Id == id);
            return VoteResult;
        }
        catch
        {
            return new VoteResultModel();
        }
    }

    public bool Save(VoteResultModel voteResultModel)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            if (voteResultModel.Id == 0)
            {
                voteResultModel.VoteDate = DateTime.Now;
                votingContext.TbVoteResults.Add(voteResultModel);
            }
            else
            {
                var edit = votingContext.TbVoteResults.FirstOrDefault(a => a.Id == voteResultModel.Id);
                if (edit == null)
                {
                    return false;
                }
                edit.Name = voteResultModel.Name;
                edit.Age = voteResultModel.Age;
                edit.JobId = voteResultModel.JobId;
                edit.ExperienceLevelId = voteResultModel.ExperienceLevelId;
                edit.CountryId = voteResultModel.CountryId;
                edit.VoteOptionId = voteResultModel.VoteOptionId;
                edit.Notes = voteResultModel.Notes;
                edit.VoteDate = DateTime.Now;
            }

            votingContext.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool Delete(int? id)
    {
        try
        {
            if (id != null)
            {
                VotingContext votingContext = new VotingContext();
                var dell = votingContext.TbVoteResults.FirstOrDefault(a => a.Id == id);
                votingContext.TbVoteResults.Remove(dell);
                votingContext.SaveChanges();
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}
