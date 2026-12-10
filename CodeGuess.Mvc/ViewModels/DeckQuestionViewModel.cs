namespace CodeGuess.Mvc.ViewModels;

// one question row on Deck/Details
public class DeckQuestionViewModel
{
    public int Id { get; set; }

    public int Number { get; set; }

    public string Code { get; set; } = "";

    public string CorrectAnswer { get; set; } = "";
}
