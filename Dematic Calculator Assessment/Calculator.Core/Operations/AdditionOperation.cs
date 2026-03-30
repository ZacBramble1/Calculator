namespace Calculator.Core.Operations;

public class AdditionOperation : OperationBase
{
    public override double Calculate()
    {
        double result = Values.Sum();

        foreach (var nested in NestedOperations)
        {
            result += nested.Calculate();
        }

        return result;
    }
}
