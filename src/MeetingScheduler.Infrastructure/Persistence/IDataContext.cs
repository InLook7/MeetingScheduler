using MeetingScheduler.Domain.Entities;

namespace MeetingScheduler.Infrastructure.Persistence;

public interface IDataContext
{
    User CreateUser(string name);

    Meeting CreateMeeting(DateTime startTime, DateTime endTime, List<int> participantIds);

    List<Meeting> GetMeetingsByUser(int userId);
}