using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VoteMaster;

public class VoteResultModel
{
    public VoteResultModel()
    {
        VoteDate = DateTime.Now;
    }

    [Key]
    [ValidateNever]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please Enter Your Name?")]
    [StringLength(80, ErrorMessage = "Name must be Less than 80")]
    public string Name { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Age")]
    public int Age { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid JobId")]
    public int JobId { get; set; }
    [ValidateNever]
    public JobModel TbJob { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid ExperienceLevelId")]
    public int ExperienceLevelId { get; set; }
    [ValidateNever]
    public ExperienceLevelModel TbExperienceLevel { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid CountryId")]
    public int CountryId { get; set; }
    [ValidateNever]
    public CountryModel TbCountry { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid VoteOptionId")]
    public int VoteOptionId { get; set; }
    [ValidateNever]
    public VoteOptionModel TbVoteOption { get; set; }

    [Required(ErrorMessage = "Please Enter Your Description?")]
    [StringLength(2000, ErrorMessage = "Description must be less than 2000")]
    public string? Notes { get; set; }  // Removed ValidateNever

    public DateTime VoteDate { get; set; }
}
