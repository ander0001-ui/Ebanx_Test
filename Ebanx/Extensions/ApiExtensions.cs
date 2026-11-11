using Microsoft.AspNetCore.Http;

namespace Ebanx.Extensions;

public static class ApiExtensions
{
    public static IResult ToProblemResult(this Exception exception)
    {
        return exception switch
        {
            ArgumentException or ArgumentOutOfRangeException => Results.BadRequest(new { message = exception.Message }),
            KeyNotFoundException => Results.NotFound(new { message = exception.Message }),
            InvalidOperationException => Results.BadRequest(new { message = exception.Message }),
            _ => Results.StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}
