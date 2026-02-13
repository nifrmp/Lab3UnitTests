using Xunit;
using MyMinLib;

namespace MyMinLibTest;

public class UnitTest1
{
    [Fact]
    public void MinOf2Numbers()
    {
        double expected = 2;
        double actual = MinTools.Min(5, 2);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void MinOf3Numbers()
    {
        double expected = 3;
        double actual = MinTools.Min(7, 3, 9);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void MinWithNegatives()
    {
        double expected = -6;
        double actual = MinTools.Min(-1, -6);
        Assert.Equal(expected, actual);
    }
}
