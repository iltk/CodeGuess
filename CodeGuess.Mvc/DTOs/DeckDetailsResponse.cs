namespace CodeGuess.Mvc.DTOs;

// used to read the API's JSON response from GET api/deck/3
public class DeckDetailsResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<DeckQuestionResponse> Questions { get; set; } = new();
}
