using CodeGuess.Api.Controllers;
using CodeGuess.Api.DTOs;
using CodeGuess.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeGuess.API.Tests.Controllers;

[TestClass]
public class GameControllerTest
{
    private Mock<IGameService> _mockGameService = null!;
    private Mock<IAnswerService> _mockAnswerService = null!;
    private GameController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockGameService = new Mock<IGameService>();
        _mockAnswerService = new Mock<IAnswerService>();
        _controller = new GameController(
            _mockGameService.Object,
            _mockAnswerService.Object,
            new Mock<ILeaderboardService>().Object);
    }

    [TestMethod]
    public async Task CreateGame_DeckNotFound_ReturnsNotFound()
    {
        // Arrange
        _mockGameService.Setup(s => s.CreateGameAsync(99))
            .ReturnsAsync((GameResponse?)null);

        // Act
        var result = await _controller.CreateGame(new CreateGameRequest { DeckId = 99 });

        // Assert
        var notFoundResult = result.Result as NotFoundResult;

        Assert.IsNotNull(notFoundResult);
        Assert.AreEqual(404, notFoundResult.StatusCode);
    }

    [TestMethod]
    public async Task JoinGame_ServiceSucceeds_ReturnsOkWithPlayerId()
    {
        // Arrange
        _mockGameService.Setup(s => s.JoinGameAsync("ABCD", It.IsAny<JoinGameRequest>()))
            .ReturnsAsync(7);

        // Act
        var result = await _controller.JoinGame("ABCD", new JoinGameRequest { Nickname = "Ann" });

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        Assert.AreEqual(7, okResult.Value);
    }

    [TestMethod]
    public async Task JoinGame_GameNotFound_ReturnsNotFound()
    {
        // Arrange
        _mockGameService.Setup(s => s.JoinGameAsync("ZZZZ", It.IsAny<JoinGameRequest>()))
            .ThrowsAsync(new KeyNotFoundException("Game ZZZZ not found."));

        // Act
        var result = await _controller.JoinGame("ZZZZ", new JoinGameRequest { Nickname = "Ann" });

        // Assert
        var notFoundResult = result.Result as NotFoundObjectResult;

        Assert.IsNotNull(notFoundResult);
        Assert.AreEqual(404, notFoundResult.StatusCode);
    }

    [TestMethod]
    [DataRow("This nickname is already taken.")]
    [DataRow("This game has already started.")]
    public async Task JoinGame_JoinNotAllowed_ReturnsBadRequest(string message)
    {
        // Arrange
        _mockGameService.Setup(s => s.JoinGameAsync("ABCD", It.IsAny<JoinGameRequest>()))
            .ThrowsAsync(new InvalidOperationException(message));

        // Act
        var result = await _controller.JoinGame("ABCD", new JoinGameRequest { Nickname = "Ann" });

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;

        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
        Assert.AreEqual(message, badRequestResult.Value);
    }

    [TestMethod]
    public async Task SubmitAnswer_AlreadyAnswered_ReturnsBadRequest()
    {
        // Arrange
        _mockAnswerService.Setup(s => s.SubmitAnswerAsync("ABCD", 7, 12))
            .ThrowsAsync(new InvalidOperationException("You already answered this question."));

        // Act
        var result = await _controller.SubmitAnswer("ABCD", new SubmitAnswerRequest { PlayerId = 7, AnswerId = 12 });

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;

        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
        Assert.AreEqual("You already answered this question.", badRequestResult.Value);
    }
}
