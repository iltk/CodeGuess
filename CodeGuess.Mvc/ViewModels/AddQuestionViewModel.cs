using System.ComponentModel.DataAnnotations;

namespace CodeGuess.Mvc.ViewModels;

// The "add question" form on Deck/Details
public class AddQuestionViewModel
{
    [Required(ErrorMessage = "Code is required.")]
    [StringLength(1000)]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Correct answer is required.")]
    [StringLength(50)]
    [Display(Name = "Correct answer")]
    public string CorrectAnswer { get; set; } = "";

    [Required(ErrorMessage = "Wrong answer is required.")]
    [StringLength(50)]
    [Display(Name = "Wrong answer 1")]
    public string WrongAnswer1 { get; set; } = "";

    [Required(ErrorMessage = "Wrong answer is required.")]
    [StringLength(50)]
    [Display(Name = "Wrong answer 2")]
    public string WrongAnswer2 { get; set; } = "";

    [Required(ErrorMessage = "Wrong answer is required.")]
    [StringLength(50)]
    [Display(Name = "Wrong answer 3")]
    public string WrongAnswer3 { get; set; } = "";
}
