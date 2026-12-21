using MyApi;
using Xunit;

namespace MyApi.Tests;

public class GreetingServiceTests
{
    private readonly GreetingService _sut = new();

    [Fact]
    public void Greet_ReturnsGreetingForName()
    {
        var result = _sut.Greet("George");

        Assert.Equal("Hello, George!", result);
    }

    [Fact]
    public void Greet_TrimsWhitespace()
    {
        var result = _sut.Greet("  George  ");

        Assert.Equal("Hello, George!", result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Greet_ThrowsForEmptyName(string name)
    {
        Assert.Throws<ArgumentException>(() => _sut.Greet(name));
    }
}
