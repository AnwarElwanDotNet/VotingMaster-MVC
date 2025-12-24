using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VoteMaster;

public class JobModel
{
    public JobModel()
    {
        TbVoteResults = new HashSet<VoteResultModel>();
    }
    [Key]
    [ValidateNever]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Please Enter Your JobName?")]
    [StringLength(100, ErrorMessage = "JobName must be Less than 100")]
    public string JobName { get; set; }
    public ICollection<VoteResultModel> TbVoteResults { get; set; }
}
