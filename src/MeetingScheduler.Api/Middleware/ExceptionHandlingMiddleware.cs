using MeetingScheduler.Application.Common.Exceptions;

namespace MeetingScheduler.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the request.");

            context.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                ValidationException => StatusCodes.Status400BadRequest,
                NoAvailableTimeSlotException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,
            };

            var response = new
            {
                statusCode = context.Response.StatusCode,
                error = ex.Message,
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}