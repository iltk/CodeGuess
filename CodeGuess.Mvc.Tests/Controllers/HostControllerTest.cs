using CodeGuess.Mvc.Controllers;
using CodeGuess.Mvc.DTOs;
using CodeGuess.Mvc.Models;
using CodeGuess.Mvc.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace CodeGuess.Mvc.Tests.Controllers;

[TestClass]
public class HostControllerTest
{
    private Mock<IDeckService> _mockDeckService = null!;
    private Mock<IGameService> _mockGameService = null!;
    private HostController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockDeckService = new Mock<IDeckService>();
        _mockGameService = new Mock<IGameService>();
        _controller = new HostController(_mockDeckService.Object, _mockGameService.Object);

        // the controller writes error messages to TempData
        _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
    }

    [TestMethod]
    public async Task Create_NoDeckPicked_RedirectsToIndexWithError()
    {
        // Act
        var result = await _controller.Create(deckId: 0);

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("Index", redirectResult.ActionName);
        Assert.AreEqual("Please pick a deck.", _controller.TempData["Error"]);
    }

    [TestMethod]
    public async Task Create_ServiceFails_RedirectsToIndexWithError()
    {
        // Arrange
        _mockGameService.Setup(s => s.CreateGameAsync(3))
            .ReturnsAsync((GameResponse?)null);

        // Act
        var result = await _controller.Create(deckId: 3);

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("Index", redirectResult.ActionName);
        Assert.AreEqual("Could not create the game. Try again.", _controller.TempData["Error"]);
    }

    [TestMethod]
    public async Task Create_GameCreated_RedirectsToLobby()
    {
        // Arrange
        _mockGameService.Setup(s => s.CreateGameAsync(3))
            .ReturnsAsync(new GameResponse { JoinCode = "ABCD" });

        // Act
        var result = await _controller.Create(deckId: 3);

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("Lobby", redirectResult.ActionName);
        Assert.AreEqual("ABCD", redirectResult.RouteValues!["joinCode"]);
    }

    [TestMethod]
    public async Task Start_ServiceFails_RedirectsToLobbyWithError()
    {
        // Arrange
        _mockGameService.Setup(s => s.StartGameAsync("ABCD"))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Start("ABCD");

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("Lobby", redirectResult.ActionName);
        Assert.AreEqual("Could not start the game. Try again.", _controller.TempData["Error"]);
    }

    [TestMethod]
    public async Task Advance_MoreQuestions_RedirectsToRound()
    {
        // Arrange
        _mockGameService.Setup(s => s.AdvanceGameAsync("ABCD"))
            .ReturnsAsync(GameState.InProgress);

        // Act
        var result = await _controller.Advance("ABCD");

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("Round", redirectResult.ActionName);
    }

    [TestMethod]
    public async Task Advance_LastQuestion_RedirectsToLeaderBoardAsFinished()
    {
        // Arrange
        _mockGameService.Setup(s => s.AdvanceGameAsync("ABCD"))
            .ReturnsAsync(GameState.Finished);

        // Act
        var result = await _controller.Advance("ABCD");

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("LeaderBoard", redirectResult.ActionName);
        Assert.AreEqual(GameState.Finished, redirectResult.RouteValues!["state"]);
    }
}
