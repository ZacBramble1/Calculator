namespace Calculator.Core.Operations;

public class DivisionOperation : OperationBase
{
    public override double Calculate()
    {
        if (!Values.Any())
            throw new InvalidOperationException("Division requires at least one value.");

        double result = Values.First();

        foreach (var value in Values.Skip(1))
        {
            if (value == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            result /= value;
        }

        foreach (var nested in NestedOperations)
        {
            var nestedResult = nested.Calculate();

            if (nestedResult == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            result /= nestedResult;
        }

        return result;
    }
}
