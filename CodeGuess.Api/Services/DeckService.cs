using CodeGuess.Api.Data;
using CodeGuess.Api.DTOs;
using CodeGuess.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeGuess.Api.Services;

public class DeckService : IDeckService
{
    private readonly AppDbContext _db;

    public DeckService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<DeckResponse>> GetDecksAsync()
    {
        return await _db.Decks
            .Select(d => new DeckResponse { Id = d.Id, Name = d.Name })
            .ToListAsync();
    }

    public async Task<DeckDetailsResponse?> GetDeckAsync(int deckId)
    {
        return await _db.Decks
            .Where(d => d.Id == deckId)
            .Select(d => new DeckDetailsResponse
            {
                Id = d.Id,
                Name = d.Name,
                Questions = d.Questions
                    .OrderBy(q => q.Position)
                    .Select(q => new DeckQuestionResponse
                    {
                        Id = q.Id,
                        Position = q.Position,
                        Code = q.Code,
                        CorrectAnswer = q.AnswerOptions.Where(a => a.IsCorrect).Select(a => a.Text).FirstOrDefault() ?? ""
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DeckResponse> CreateDeckAsync(CreateDeckRequest request)
    {
        var deck = new Deck { Name = request.Name };

        _db.Decks.Add(deck);
        await _db.SaveChangesAsync();

        return new DeckResponse { Id = deck.Id, Name = deck.Name };
    }

    // also deletes its questions and any games played with it 
    public async Task<bool> DeleteDeckAsync(int deckId)
    {
        var deck = await _db.Decks.FindAsync(deckId);
        if (deck == null)
            return false;

        _db.Decks.Remove(deck);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddQuestionAsync(int deckId, CreateQuestionRequest request)
    {
        if (!await _db.Decks.AnyAsync(d => d.Id == deckId))
            return false;

        var options = new List<AnswerOption>
        {
            new() { Text = request.CorrectAnswer, IsCorrect = true },
            new() { Text = request.WrongAnswer1 },
            new() { Text = request.WrongAnswer2 },
            new() { Text = request.WrongAnswer3 },
        };

        // positions start at 0, so the count is the next free position                                                                                                                    
        int nextPosition = await _db.Questions.CountAsync(q => q.DeckId == deckId);  
        
        _db.Questions.Add(new Question
        {
            DeckId = deckId,
            Position =nextPosition,
            Code = request.Code,
            AnswerOptions = options.OrderBy(_ => Random.Shared.Next()).ToList()   // so the right answer isn't always A
        });

        await _db.SaveChangesAsync();
        return true;
    }
}
