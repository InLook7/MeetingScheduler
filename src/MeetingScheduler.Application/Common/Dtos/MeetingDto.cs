namespace MeetingScheduler.Application.Common.Dtos;

public record MeetingDto(
    int Id,
    DateTime StartTime,
    DateTime EndTime,
    List<int> ParticipantIds);