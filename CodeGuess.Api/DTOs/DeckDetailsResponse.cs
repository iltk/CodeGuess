namespace CodeGuess.Api.DTOs;

// GET api/deck/3   a deck with its questions, in game order
public class DeckDetailsResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<DeckQuestionResponse> Questions { get; set; } = new();
}
