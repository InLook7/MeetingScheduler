using Mediator;
using MeetingScheduler.Application.Common.Dtos;
using MeetingScheduler.Application.Common.Interfaces;
using MeetingScheduler.Application.Common.Mappings;

namespace MeetingScheduler.Application.Meetings.Commands;

public record CreateMeetingCommand(
    DateTime StartTime,
    DateTime EndTime,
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
        var meeting = _context.CreateMeeting(
            request.StartTime,
            request.EndTime,
            request.ParticipantIds);

        return meeting.ToMeetingDto();
    }
}