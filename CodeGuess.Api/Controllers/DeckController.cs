using CodeGuess.Api.DTOs;
using CodeGuess.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeGuess.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeckController : ControllerBase
{
    private readonly IDeckService _deckService;

    public DeckController(IDeckService deckService)
    {
        _deckService = deckService;
    }

    // GET api/deck
    [HttpGet]
    public async Task<ActionResult<List<DeckResponse>>> GetDecks()
    {
        try
        {
            return Ok(await _deckService.GetDecksAsync());
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal server error");
        }
    }

    // GET api/deck/3
    [HttpGet("{deckId}")]
    public async Task<ActionResult<DeckDetailsResponse>> GetDeck(int deckId)
    {
        var deck = await _deckService.GetDeckAsync(deckId);

        if (deck == null)
            return NotFound();

        return Ok(deck);
    }

    // POST api/deck   body: { "name": "C# Basics" }
    [HttpPost]
    public async Task<ActionResult<DeckResponse>> CreateDeck(CreateDeckRequest request)
    {
        return Ok(await _deckService.CreateDeckAsync(request));
    }

    // DELETE api/deck/3
    [HttpDelete("{deckId}")]
    public async Task<ActionResult> DeleteDeck(int deckId)
    {
        if (!await _deckService.DeleteDeckAsync(deckId))
            return NotFound();

        return NoContent();
    }

    // POST api/deck/3/questions
    [HttpPost("{deckId}/questions")]
    public async Task<ActionResult> AddQuestion(int deckId, CreateQuestionRequest request)
    {
        if (!await _deckService.AddQuestionAsync(deckId, request))
            return NotFound();

        return NoContent();
    }
}
