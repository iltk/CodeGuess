
using CodeGuess.Api.Services;

[TestClass]
public class ScoreCalculatorTests
{
    [TestMethod]
    [DataRow(0.1)]
    [DataRow(0.5)]
    public void Calculate_FastResponse_ReturnsFullPoints(double responseTime)
    {
        // fast repsonse if less than or eqaul to 0.5sec
        
        // Arrange
        double expected = 1000;

        // Act
        double actual = ScoreCalculator.Calculate(responseTime);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [DataRow(1.0, 950.0)]
    [DataRow(5.0, 750.0)]
    [DataRow(10.0, 500.0)]
    public void Calculate_RegularResponse_ReturnsCorrectPoints(double responseTime, double expected)
    {

        // Act
        double actual = ScoreCalculator.Calculate(responseTime);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Calculate_ZeroResponseTime_ThrowsException()
    {
        // Arrange
        double responseTime = 0;

        // Act
        Action act = () => ScoreCalculator.Calculate(responseTime);

        // Assert
        Assert.ThrowsException<InvalidOperationException>(act);
    }
}