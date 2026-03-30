using Calculator.Core.Interfaces;

namespace Calculator.Core.Operations;

public abstract class OperationBase : IOperation
{
    public List<double> Values { get; set; } = new();
    public List<IOperation> NestedOperations { get; set; } = new();

    public abstract double Calculate();
}
