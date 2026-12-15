using Shouldly;
using static SumOfProperDivisors.Lib.SumOfProperDivisors;

namespace SumOfProperDivisors.Tests;

public class SumTests
{
    [Fact]
    public void SumOfDivisorsOfZero()
    {
        Calculate(0).ShouldBe(0);
    }

    [Fact]
    public void SumOfDivisorsOfOne()
    {
        Calculate(1).ShouldBe(1);
    }

    /// <summary>
    /// Proper divisors of 10 are
    /// 1, 2, 5
    /// Sum: 8
    /// </summary>
    [Fact]
    public void SumOfDivisorsOf10()
    {
        Calculate(10).ShouldBe(8);
    }

    /// <summary>
    /// Proper divisors of 36 are
    /// 1 + 2 + 3 + 4 + 6 + 9 + 12 + 18 = 55 
    /// </summary>
    [Fact]
    public void SumOfDivisorsOf36()
    {
        Calculate(36).ShouldBe(55);
    }
}
