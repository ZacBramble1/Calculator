using Calculator.Core.Operations;
using Calculator.Core.Interfaces;

namespace Calculator.Tests;

public class OperationTests
{
    [Fact]
    public void Addition_Should_Return_Correct_Result()
    {
        var addition = new AdditionOperation
        {
            Values = new List<double> { 2, 3 }
        };

        var result = addition.Calculate();

        Assert.Equal(5, result);
    }

    [Fact]
    public void Multiplication_Should_Return_Correct_Result()
    {
        var multiplication = new MultiplicationOperation
        {
            Values = new List<double> { 4, 5 }
        };

        var result = multiplication.Calculate();

        Assert.Equal(20, result);
    }

    [Fact]
    public void Nested_Operation_Should_Return_25()
    {
        var addition = new AdditionOperation
        {
            Values = new List<double> { 2, 3 },
            NestedOperations = new List<IOperation>
            {
                new MultiplicationOperation
                {
                    Values = new List<double> { 4, 5 }
                }
            }
        };

        var result = addition.Calculate();

        Assert.Equal(25, result);
    }

    [Fact]
    public void Division_By_Zero_Should_Throw_Exception()
    {
        var division = new DivisionOperation
        {
            Values = new List<double> { 10, 0 }
        };

        Assert.Throws<DivideByZeroException>(() => division.Calculate());
    }

    [Fact]
    public void Subtraction_Should_Work_Correctly()
    {
        var subtraction = new SubtractionOperation
        {
            Values = new List<double> { 10, 3, 2 }
        };

        var result = subtraction.Calculate();

        Assert.Equal(5, result);
    }
}