using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace VoteMaster;

public class ClsVotingOptional
{
    public List<VoteOptionModel> GetAllVotingOptional()
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var VoteOptional = votingContext.TbVoteOptions.Include(vo => vo.TbVote).ToList();
            return VoteOptional;
        }
        catch
        {
            return new List<VoteOptionModel>();
        }
    }

    public VoteOptionModel EditById(int? id)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var voteOptional = votingContext.TbVoteOptions.FirstOrDefault(a => a.Id == id);
            return voteOptional;
        }
        catch
        {
            return new VoteOptionModel();
        }
    }

    public bool Save(VoteOptionModel voteOptionModel)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            if (voteOptionModel.Id == 0)
            {
                votingContext.TbVoteOptions.Add(voteOptionModel);
            }
            else
            {
                var editOptions = votingContext.TbVoteOptions.FirstOrDefault(a => a.Id == voteOptionModel.Id);
                if (editOptions == null)
                {
                    return false;
                }
                editOptions.Name = voteOptionModel.Name;
                editOptions.VoteId = voteOptionModel.VoteId;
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
                var dell = votingContext.TbVoteOptions.FirstOrDefault(a => a.Id == id);
                votingContext.TbVoteOptions.Remove(dell);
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
