using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VoteMaster;

public class ExperienceLevelModel
{
    public ExperienceLevelModel()
    {
        TbVoteResult = new HashSet<VoteResultModel>();
    }
    [Key]
    [ValidateNever]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please Enter Experience Level Name")]
    [StringLength(100, ErrorMessage = "Name must be less than 100")]
    public string ExperienceName { get; set; }
    public ICollection<VoteResultModel> TbVoteResult { get; set; }
}
