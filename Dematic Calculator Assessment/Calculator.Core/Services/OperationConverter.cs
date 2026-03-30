using Calculator.Core.DTOs;
using Calculator.Core.Factory;
using Calculator.Core.Interfaces;

namespace Calculator.Core.Services;

public static class OperationConverter
{
    public static IOperation Convert(OperationDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.ID))
            throw new InvalidOperationException("Operation ID is required.");

        var operation = OperationFactory.Create(dto.ID);

        if (dto.Value != null)
        {
            operation.GetType().GetProperty("Values")?
                .SetValue(operation, dto.Value);
        }

        if (dto.Operation != null)
        {
            var nestedOperation = Convert(dto.Operation);

            var nestedList = operation.GetType()
                .GetProperty("NestedOperations")?
                .GetValue(operation) as List<IOperation>;

            nestedList?.Add(nestedOperation);
        }

        return operation;
    }
}
