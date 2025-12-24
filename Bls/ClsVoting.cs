namespace VoteMaster;

public class ClsVoting
{
  public List<VoteModel> GetAllVotes()
  {
    try
    {
      VotingContext votingContext = new VotingContext();
      var Voting = votingContext.TbVote.ToList();
      return Voting;
    }
    catch
    {
      return new List<VoteModel>();
    }

  }

  public VoteModel GetVotesById(int? id)
  {
    try
    {
      VotingContext votingContext = new VotingContext();
      var voting = votingContext.TbVote.FirstOrDefault(a => a.Id == id);
      return voting;
    }
    catch
    {
      return new VoteModel();
    }

  }

  public bool Save(VoteModel voting)
  {
    try
    {
      VotingContext votingContext = new VotingContext();
      if (voting.Id == 0)
      {
        voting.StartDate = DateTime.Now;
        voting.EndDate = DateTime.Now;
        votingContext.TbVote.Add(voting);
      }
      else
      {
        var entity = votingContext.TbVote.FirstOrDefault(a => a.Id == voting.Id);
        if (entity == null)
        {
          return false;
        }
        entity.Name = voting.Name;
        entity.Description = voting.Description;
        entity.StartDate = DateTime.Now;
        entity.EndDate = DateTime.Now;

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
        var deleteVoting = votingContext.TbVote.FirstOrDefault(a => a.Id == id);
        votingContext.TbVote.Remove(deleteVoting);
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