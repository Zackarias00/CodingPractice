using CodingPractice.Core.Problems;

namespace CodingPractice.Tests;

public class ExampleProblemTests
{
    [Fact]
    public void Add_TwoPositiveNumbers_ReturnsCorrectSum()
    {
        var result = ExampleProblem.Add(2, 3);

        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_NegativeAndPositive_ReturnsCorrectSum()
    {
        var result = ExampleProblem.Add(-2, 5);

        Assert.Equal(3, result);
    }
}
