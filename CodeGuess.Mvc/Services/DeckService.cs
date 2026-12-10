using CodeGuess.Mvc.DTOs;

namespace CodeGuess.Mvc.Services;

public class DeckService : IDeckService
{
    private readonly HttpClient _http;

    public DeckService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<DeckResponse>> GetDecksAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<DeckResponse>>("api/deck") ?? new();
        }
        catch (HttpRequestException)
        {
            return new(); 
        }
    }

    public async Task<DeckDetailsResponse?> GetDeckAsync(int deckId)
    {
        try
        {
            var response = await _http.GetAsync($"api/deck/{deckId}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<DeckDetailsResponse>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<bool> CreateDeckAsync(string name)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/deck", new { name });
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task<bool> DeleteDeckAsync(int deckId)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/deck/{deckId}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task<bool> AddQuestionAsync(int deckId, CreateQuestionRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync($"api/deck/{deckId}/questions", request);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
