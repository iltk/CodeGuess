using System.ComponentModel.DataAnnotations;

namespace CodeGuess.Api.DTOs;

// POST api/deck/3/questions   a code snippet with one right and three wrong answers
public class CreateQuestionRequest
{
    [Required, StringLength(1000)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string CorrectAnswer { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string WrongAnswer1 { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string WrongAnswer2 { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string WrongAnswer3 { get; set; } = string.Empty;
}
