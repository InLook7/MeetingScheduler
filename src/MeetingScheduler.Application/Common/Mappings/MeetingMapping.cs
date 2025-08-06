using MeetingScheduler.Application.Common.Dtos;
using MeetingScheduler.Domain.Entities;

namespace MeetingScheduler.Application.Common.Mappings;

public static class MeetingMapping
{
    public static MeetingDto ToMeetingDto(this Meeting meeting)
    {
        return new MeetingDto(
            meeting.Id,
            meeting.StartTime,
            meeting.EndTime,
            meeting.ParticipantIds.ToList()
        );
    }

    public static IEnumerable<MeetingDto> ToMeetingDtos(this IEnumerable<Meeting> meetings)
    {
        return meetings.Select(ToMeetingDto).ToList();
    }
}