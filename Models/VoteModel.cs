using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VoteMaster;

public class VoteModel
{
    public VoteModel()
    {
        TbVoteOption = new HashSet<VoteOptionModel>();
    }
    [Key]
    [ValidateNever]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please Enter Vote Name")]
    [StringLength(100, ErrorMessage = "Name must be less than 100")]
    public string Name { get; set; }

    [StringLength(1000, ErrorMessage = "Description must be less than 1000")]
    public string Description { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Now;

    public DateTime EndDate { get; set; } = DateTime.Now.AddDays(7);

    public ICollection<VoteOptionModel> TbVoteOption { get; set; }
}
