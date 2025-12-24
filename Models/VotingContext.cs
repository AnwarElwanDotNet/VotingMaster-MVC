using Microsoft.EntityFrameworkCore;
namespace VoteMaster;

public class VotingContext : DbContext
{
    public VotingContext(DbContextOptions<VotingContext> options)
       : base(options)
    {
    }

    public VotingContext()
    {
    }

    public virtual DbSet<VoteResultModel> TbVoteResults { get; set; }
    public virtual DbSet<JobModel> TbJobs { get; set; }
    public virtual DbSet<ExperienceLevelModel> TbExperienceLevels { get; set; }
    public virtual DbSet<CountryModel> TbCountries { get; set; }
    public virtual DbSet<VoteOptionModel> TbVoteOptions { get; set; }
    public virtual DbSet<VoteModel> TbVote { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=VoteMasterDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VoteResultModel>(entity =>
        {
            entity.HasOne(j => j.TbJob).WithMany(j => j.TbVoteResults).HasForeignKey(a => a.JobId);
            entity.HasOne(x => x.TbExperienceLevel).WithMany(x => x.TbVoteResult).HasForeignKey(a => a.ExperienceLevelId);
            entity.HasOne(c => c.TbCountry).WithMany(c => c.TbVoteResult).HasForeignKey(a => a.CountryId);
            entity.HasOne(o => o.TbVoteOption).WithMany(o => o.TbVoteResult).HasForeignKey(a => a.VoteOptionId);
        });

        modelBuilder.Entity<VoteOptionModel>(entity =>
        {
            entity.HasOne(v => v.TbVote).WithMany(v => v.TbVoteOption).HasForeignKey(a => a.VoteId);
        });
    }


    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<string>().HaveMaxLength(200);
        configurationBuilder.Properties<decimal>().HaveColumnType("decimal(8,2)");
        configurationBuilder.Properties<DateTime>().HaveColumnType("DateTime");
    }
}
