using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VoteMaster;

public class VoteOptionModel
{

    [Key]
    [ValidateNever]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please Enter Vote Option Name")]
    [StringLength(100, ErrorMessage = "Name must be less than 100")]
    public string Name { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a Vote")]
    public int? VoteId { get; set; }
    [ValidateNever]
    public VoteModel TbVote { get; set; }
    [ValidateNever]
    public ICollection<VoteResultModel> TbVoteResult { get; set; }
}
