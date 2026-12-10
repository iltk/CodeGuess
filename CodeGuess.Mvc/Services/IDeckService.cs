using CodeGuess.Mvc.DTOs;

namespace CodeGuess.Mvc.Services;

public interface IDeckService
{
    Task<List<DeckResponse>> GetDecksAsync();

    // null if the deck doesn't exist or the API can't be reached
    Task<DeckDetailsResponse?> GetDeckAsync(int deckId);

    Task<bool> CreateDeckAsync(string name);

    Task<bool> DeleteDeckAsync(int deckId);

    Task<bool> AddQuestionAsync(int deckId, CreateQuestionRequest request);
}
