using Xunit;

namespace HolaMundoDocker.Tests;

public class UnitTest1
{
    [Fact]
    public void GetMessage_ReturnsHelloWorld()
    {
        // Arrange
        string expected = "Hello World!";

        // Act
        string actual = HelloWorldService.GetMessage();

        // Assert
        Assert.Equal(expected, actual);
    }
}