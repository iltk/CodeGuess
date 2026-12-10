using System.ComponentModel.DataAnnotations;

namespace CodeGuess.Mvc.ViewModels;

// Deck/Index: every deck + the "new deck" form
public class DeckListViewModel
{
    public List<DeckViewModel> Decks { get; set; } = new();

    [Required(ErrorMessage = "Deck name is required.")]
    [StringLength(50)]
    public string NewDeckName { get; set; } = "";
}
