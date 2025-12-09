using Xunit;

namespace MyProject.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_TwoNumbers_ReturnsCorrectSum()
    {
       
        var calculator = new Calculator();
        int a = 3;
        int b = 5;
        int expected = 8;

        int result = calculator.Add(a, b);

        
        Assert.Equal(expected, result);
    }
}
