using Mediator;
using MeetingScheduler.Application.Meetings.Commands;

namespace MeetingScheduler.Api.Endpoints;

public static class MeetingEndpoints
{
    public static void MapMeetingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/meetings");

        group.MapPost("/", CreateMeeting);
    }

    private static async Task<IResult> CreateMeeting(
        CreateMeetingCommand request,
        IMediator mediator)
    {
        var result = await mediator.Send(request);

        return TypedResults.Created(string.Empty, result);
    }
}