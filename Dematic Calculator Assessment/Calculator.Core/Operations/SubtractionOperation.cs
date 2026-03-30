namespace Calculator.Core.Operations;

public class SubtractionOperation : OperationBase
{
    public override double Calculate()
    {
        if (!Values.Any())
            throw new InvalidOperationException("Subtraction requires at least one value.");

        double result = Values.First();

        foreach (var value in Values.Skip(1))
        {
            result -= value;
        }

        foreach (var nested in NestedOperations)
        {
            result -= nested.Calculate();
        }

        return result;
    }
}
