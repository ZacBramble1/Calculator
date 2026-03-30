namespace Calculator.Core.Operations;

public class MultiplicationOperation : OperationBase
{
    public override double Calculate()
    {
        double result = Values.Any() ? Values.Aggregate((a, b) => a * b) : 1;

        foreach (var nested in NestedOperations)
        {
            result *= nested.Calculate();
        }

        return result;
    }
}
