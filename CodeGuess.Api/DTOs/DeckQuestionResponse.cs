namespace CodeGuess.Api.DTOs;

// one question in a DeckDetailsResponse
public class DeckQuestionResponse
{
    public int Id { get; set; }

    public int Position { get; set; }

    public string Code { get; set; } = string.Empty;

    public string CorrectAnswer { get; set; } = string.Empty;
}
