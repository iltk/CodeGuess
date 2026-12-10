namespace CodeGuess.Mvc.DTOs;

// sent to POST api/deck/3/questions
public class CreateQuestionRequest
{
    public string Code { get; set; } = string.Empty;

    public string CorrectAnswer { get; set; } = string.Empty;

    public string WrongAnswer1 { get; set; } = string.Empty;

    public string WrongAnswer2 { get; set; } = string.Empty;

    public string WrongAnswer3 { get; set; } = string.Empty;
}
