using Mediator;
using MeetingScheduler.Application.Common.Dtos;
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
        var meetings = _context.GetMeetingsByUser(request.UserId);

        return meetings.ToMeetingDtos();
    }
}