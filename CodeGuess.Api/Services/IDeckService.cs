using CodeGuess.Api.DTOs;

namespace CodeGuess.Api.Services;

public interface IDeckService
{
    Task<List<DeckResponse>> GetDecksAsync();

    // null if the deck doesn't exist
    Task<DeckDetailsResponse?> GetDeckAsync(int deckId);

    Task<DeckResponse> CreateDeckAsync(CreateDeckRequest request);

    // false if the deck doesn't exist
    Task<bool> DeleteDeckAsync(int deckId);

    // false if the deck doesn't exist
    Task<bool> AddQuestionAsync(int deckId, CreateQuestionRequest request);
}
