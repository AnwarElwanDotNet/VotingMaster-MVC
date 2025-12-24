namespace VoteMaster;

public class ClsExperience
{
    public List<ExperienceLevelModel> GetAllExperience()
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var Experience = votingContext.TbExperienceLevels.ToList();
            return Experience;

        }
        catch
        {
            return new List<ExperienceLevelModel>();
        }
    }

    public ExperienceLevelModel editExperienceById(int? id)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var Experience = votingContext.TbExperienceLevels.FirstOrDefault(a => a.Id == id);
            return Experience;
        }
        catch
        {
            return new ExperienceLevelModel();
        }
    }

    public bool Save(ExperienceLevelModel experienceLevelModel)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            if (experienceLevelModel.Id == 0)
            {
                votingContext.TbExperienceLevels.Add(experienceLevelModel);
            }
            else
            {
                var editExperience = votingContext.TbExperienceLevels.FirstOrDefault(a => a.Id == experienceLevelModel.Id);
                if (editExperience == null)
                {
                    return false;
                }
                editExperience.ExperienceName = experienceLevelModel.ExperienceName;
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
                var deleteExperience = votingContext.TbExperienceLevels.FirstOrDefault(a => a.Id == id);
                votingContext.TbExperienceLevels.Remove(deleteExperience);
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
