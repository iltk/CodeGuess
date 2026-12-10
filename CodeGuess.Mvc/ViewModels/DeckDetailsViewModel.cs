namespace CodeGuess.Mvc.ViewModels;

// Deck/Details: one deck, its questions + the "add question" form
public class DeckDetailsViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public List<DeckQuestionViewModel> Questions { get; set; } = new();

    public AddQuestionViewModel NewQuestion { get; set; } = new();
}
