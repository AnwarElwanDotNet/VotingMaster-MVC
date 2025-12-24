namespace VoteMaster;

public class ClsJobs
{
    public List<JobModel> GetAllJobs()
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var Jobs = votingContext.TbJobs.ToList();
            return Jobs;
        }
        catch
        {
            return new List<JobModel>();
        }
    }

    public JobModel editJobById(int? id)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            var Jobs = votingContext.TbJobs.FirstOrDefault(a => a.Id == id);
            return Jobs;
        }
        catch
        {
            return new JobModel();
        }
    }

    public bool SaveJob(JobModel job)
    {
        try
        {
            VotingContext votingContext = new VotingContext();
            if (job.Id == 0)
            {
                votingContext.Add(job);
            }
            else
            {
                var editJob = votingContext.TbJobs.FirstOrDefault(a => a.Id == job.Id);
                if (editJob == null)
                {
                    return false;
                }
                editJob.JobName = job.JobName;
            }

            votingContext.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteJob(int? id)
    {
        try
        {
            if (id != null)
            {
                VotingContext votingContext = new VotingContext();
                var deleteJob = votingContext.TbJobs.FirstOrDefault(a => a.Id == id);
                votingContext.Remove(deleteJob);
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
