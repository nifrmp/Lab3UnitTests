using Xunit;
using MyRootLib;

namespace MyRootLibTest;

public class UnitTest1
{
    [Fact]
    public void RootOf4ShouldBe2()
    {
        // Arrange
        double number = 4;
        double expected = 2;

        // Act
        double actual = Root.MyRoot(number);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RootOf9ShouldBe3()
    {
        double number = 9;
        double expected = 3;

        double actual = Root.MyRoot(number);

        Assert.Equal(expected, actual);
    }
}
