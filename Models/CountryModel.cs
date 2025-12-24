using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VoteMaster;

public class CountryModel
{
    public CountryModel()
    {
        TbVoteResult = new HashSet<VoteResultModel>();
    }
    [Key]
    [ValidateNever]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please Enter CountryName")]
    [StringLength(100, ErrorMessage = "CountryName must be less than 100")]
    public string CountryName { get; set; }

    public ICollection<VoteResultModel> TbVoteResult { get; set; }
}
