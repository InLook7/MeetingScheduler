using Mediator;
using MeetingScheduler.Application.Common.Dtos;
using MeetingScheduler.Application.Common.Exceptions;
using MeetingScheduler.Application.Common.Interfaces;
using MeetingScheduler.Application.Common.Mappings;

namespace MeetingScheduler.Application.Meetings.Queries;

public record GetMeetingsByUserQuery(int UserId) : IRequest<IEnumerable<MeetingDto>>;

public class GetMeetingsByUserHandler : IRequestHandler<GetMeetingsByUserQuery, IEnumerable<MeetingDto>>
{
    private readonly IDataContext _context;

    public GetMeetingsByUserHandler(IDataContext context)
    {
        _context = context;
    }

    public async ValueTask<IEnumerable<MeetingDto>> Handle(GetMeetingsByUserQuery request, CancellationToken cancellationToken)
    {
        var user = _context.GetUserById(request.UserId);
        if (user == null)
        {
            throw new NotFoundException($"User with ID: {request.UserId} does not exist.");
        }

        var meetings = _context.GetMeetingsByUser(request.UserId);

        return meetings.ToMeetingDtos();
    }
}