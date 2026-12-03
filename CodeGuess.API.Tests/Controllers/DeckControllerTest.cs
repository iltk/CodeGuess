using CodeGuess.Api.Controllers;
using CodeGuess.Api.DTOs;
using CodeGuess.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CodeGuess.API.Tests.Controllers;

[TestClass]
public class DeckControllerTest
{
    
    private Mock<IDeckService> _mockService = null!;
    private DeckController _controller = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IDeckService>();
        _controller = new DeckController(_mockService.Object);
        
    }
    
    [TestMethod]
    [DataRow(0)]
    [DataRow(2)]
    public async Task GetDecks_ServiceSucceeds_ReturnsOkWithDecks(int deckCount)
    {
        // Arrange
        var fakeDecks = new List<DeckResponse>();

        for (int i = 1; i <= deckCount; i++)
        {
            fakeDecks.Add(new DeckResponse
            {
                Id = i,
                Name = $"Deck {i}"
            });
        }

        _mockService.Setup(s => s.GetDecksAsync())
            .ReturnsAsync(fakeDecks);

        // Act
        var result = await _controller.GetDecks();

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        Assert.AreSame(fakeDecks, okResult.Value);
    }

    
    
    
    
}