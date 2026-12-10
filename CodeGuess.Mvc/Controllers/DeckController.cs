using CodeGuess.Mvc.DTOs;
using CodeGuess.Mvc.Services;
using CodeGuess.Mvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeGuess.Mvc.Controllers;

[Authorize]
public class DeckController : Controller
{
    private readonly IDeckService _deckService;

    public DeckController(IDeckService deckService)
    {
        _deckService = deckService;
    }

    // GET /Deck
    public async Task<IActionResult> Index()
    {
        return View(await LoadListAsync(new DeckListViewModel()));
    }

    [HttpPost]
    public async Task<IActionResult> Create(DeckListViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Index", await LoadListAsync(model));

        if (!await _deckService.CreateDeckAsync(model.NewDeckName.Trim()))
        {
            ModelState.AddModelError(string.Empty, "Could not create the deck. Try again.");
            return View("Index", await LoadListAsync(model));
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int deckId)
    {
        if (!await _deckService.DeleteDeckAsync(deckId))
            TempData["Error"] = "Could not delete the deck. Try again.";

        return RedirectToAction("Index");
    }

    // GET /Deck/Details/3
    public async Task<IActionResult> Details(int id)
    {
        var model = await LoadDetailsAsync(id);
        if (model == null)
        {
            TempData["Error"] = "Could not load the deck.";
            return RedirectToAction("Index");
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddQuestion(int id, [Bind(Prefix = "NewQuestion")] AddQuestionViewModel question)
    {
        if (ModelState.IsValid)
        {
            var request = new CreateQuestionRequest
            {
                Code = question.Code,
                CorrectAnswer = question.CorrectAnswer.Trim(),
                WrongAnswer1 = question.WrongAnswer1.Trim(),
                WrongAnswer2 = question.WrongAnswer2.Trim(),
                WrongAnswer3 = question.WrongAnswer3.Trim()
            };

            if (await _deckService.AddQuestionAsync(id, request))
                return RedirectToAction("Details", new { id });

            ModelState.AddModelError(string.Empty, "Could not add the question. Try again.");
        }

        var model = await LoadDetailsAsync(id);
        if (model == null)
        {
            TempData["Error"] = "Could not load the deck.";
            return RedirectToAction("Index");
        }

        model.NewQuestion = question;
        return View("Details", model);
    }

    // helpers

    private async Task<DeckListViewModel> LoadListAsync(DeckListViewModel model)
    {
        var decks = await _deckService.GetDecksAsync();

        model.Decks = decks
            .Select(deck => new DeckViewModel { Id = deck.Id, Name = deck.Name })
            .ToList();

        return model;
    }

    private async Task<DeckDetailsViewModel?> LoadDetailsAsync(int id)
    {
        var deck = await _deckService.GetDeckAsync(id);
        if (deck == null)
            return null;

        return new DeckDetailsViewModel
        {
            Id = deck.Id,
            Name = deck.Name,
            Questions = deck.Questions
                .Select(question => new DeckQuestionViewModel
                {
                    Id = question.Id,
                    Number = question.Position + 1,  
                    Code = question.Code,
                    CorrectAnswer = question.CorrectAnswer
                })
                .ToList()
        };
    }
}
