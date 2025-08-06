using Mediator;
using MeetingScheduler.Application.Common.Dtos;
using MeetingScheduler.Application.Common.Interfaces;
using MeetingScheduler.Application.Common.Mappings;

namespace MeetingScheduler.Application.Meetings.Commands;

public record CreateMeetingCommand(
    int DurationMinutes,
    DateTime EarliestStart,
    DateTime LatestEnd,
    List<int> ParticipantIds) : IRequest<MeetingDto>;

public class CreateMeetingHandler : IRequestHandler<CreateMeetingCommand, MeetingDto>
{
    private readonly IDataContext _context;

    public CreateMeetingHandler(IDataContext context)
    {
        _context = context;
    }

    public async ValueTask<MeetingDto> Handle(CreateMeetingCommand request, CancellationToken cancellationToken)
    {
        var duration = TimeSpan.FromMinutes(request.DurationMinutes);
        var current = request.EarliestStart;

        var meetings = _context.GetMeetingsForUsers(request.EarliestStart, request.LatestEnd, request.ParticipantIds);

        foreach (var meeting in meetings)
        {
            if (current + duration <= meeting.StartTime)
            {
                var slot = _context.CreateMeeting(current, current + duration, request.ParticipantIds);
                return slot.ToMeetingDto();
            }

            if (meeting.EndTime > current)
                current = meeting.EndTime;
        }

        // back-to-back meetings
        if (current + duration <= request.LatestEnd)
        {
            var proposed = _context.CreateMeeting(current, current + duration, request.ParticipantIds);
            return proposed.ToMeetingDto();
        }

        throw new InvalidOperationException("No available time slot found.");
    }
}