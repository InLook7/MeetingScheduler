using Mediator;
using MeetingScheduler.Application.Meetings.Queries;
using MeetingScheduler.Application.Users.Commands;

namespace MeetingScheduler.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/users");

        group.MapPost("/", CreateUser);
        group.MapGet("/{userId}/meetings", GetMeetingsByUser);
    }

    private static async Task<IResult> CreateUser(
        CreateUserCommand request,
        IMediator mediator)
    {
        var result = await mediator.Send(request);

        return TypedResults.Created();
    }

    private static async Task<IResult> GetMeetingsByUser(
        int userId,
        IMediator mediator)
    {
        var result = await mediator.Send(new GetMeetingsByUserQuery(userId));

        return TypedResults.Ok(result);
    }
}