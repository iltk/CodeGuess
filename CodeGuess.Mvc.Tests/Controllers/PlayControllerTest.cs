using CodeGuess.Mvc.Controllers;
using CodeGuess.Mvc.DTOs;
using CodeGuess.Mvc.Services;
using CodeGuess.Mvc.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace CodeGuess.Mvc.Tests.Controllers;

[TestClass]
public class PlayControllerTest
{
    private Mock<IGameService> _mockGameService = null!;
    private PlayController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockGameService = new Mock<IGameService>();
        _controller = new PlayController(_mockGameService.Object, new Mock<IDeckService>().Object);
        _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
    }

    [TestMethod]
    public async Task Join_InvalidModel_ReturnsIndexView()
    {
        // Arrange
        var model = new JoinGameViewModel { JoinCode = "", Nickname = "Ann" };
        _controller.ModelState.AddModelError("JoinCode", "Joining game is required");

        // Act
        var result = await _controller.Join(model);

        // Assert
        var viewResult = result as ViewResult;

        Assert.IsNotNull(viewResult);
        Assert.AreEqual("Index", viewResult.ViewName);
        Assert.AreSame(model, viewResult.Model);
    }

    [TestMethod]
    public async Task Join_ServiceReturnsError_ReturnsIndexViewWithError()
    {
        // Arrange
        var model = new JoinGameViewModel { JoinCode = "ABCD", Nickname = "Ann" };
        _mockGameService.Setup(s => s.JoinGameAsync(It.IsAny<JoinGameRequest>()))
            .ReturnsAsync(((int?)null, "This nickname is already taken."));

        // Act
        var result = await _controller.Join(model);

        // Assert
        var viewResult = result as ViewResult;

        Assert.IsNotNull(viewResult);
        Assert.AreEqual("Index", viewResult.ViewName);
        Assert.AreEqual("This nickname is already taken.", _controller.ModelState[string.Empty]!.Errors[0].ErrorMessage);
    }

    [TestMethod]
    public async Task Join_Success_RedirectsToGameWithUpperCaseCode()
    {
        // Arrange
        var model = new JoinGameViewModel { JoinCode = " abcd ", Nickname = "Ann" };
        _mockGameService.Setup(s => s.JoinGameAsync(It.IsAny<JoinGameRequest>()))
            .ReturnsAsync(((int?)7, (string?)null));

        // Act
        var result = await _controller.Join(model);

        // Assert
        var redirectResult = result as RedirectToActionResult;

        Assert.IsNotNull(redirectResult);
        Assert.AreEqual("Game", redirectResult.ActionName);
        Assert.AreEqual("ABCD", redirectResult.RouteValues!["joinCode"]);
        Assert.AreEqual(7, redirectResult.RouteValues["playerId"]);
    }
}
