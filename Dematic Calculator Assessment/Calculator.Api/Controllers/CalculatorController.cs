using Calculator.Core.DTOs;
using Calculator.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculatorController : ControllerBase
{
    [HttpPost]
    public IActionResult Calculate([FromBody] MathsDto maths)
    {
        if (maths?.Operation == null)
            return BadRequest("Invalid input.");

        var operation = OperationConverter.Convert(maths.Operation);
        var result = operation.Calculate();

        return Ok(new { result });
    }
}
