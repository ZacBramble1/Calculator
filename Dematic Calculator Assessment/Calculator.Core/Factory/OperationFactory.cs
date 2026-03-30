using Calculator.Core.Interfaces;
using Calculator.Core.Operations;

namespace Calculator.Core.Factory;

public static class OperationFactory
{
    public static IOperation Create(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Operation ID cannot be null or empty.");

        return id.Trim().ToLower() switch
        {
            "plus" => new AdditionOperation(),
            "addition" => new AdditionOperation(),

            "minus" => new SubtractionOperation(),
            "subtraction" => new SubtractionOperation(),

            "multiplication" => new MultiplicationOperation(),
            "multiply" => new MultiplicationOperation(),

            "division" => new DivisionOperation(),
            "divide" => new DivisionOperation(),

            _ => throw new InvalidOperationException($"Unknown operation type: {id}")
        };
    }
}
