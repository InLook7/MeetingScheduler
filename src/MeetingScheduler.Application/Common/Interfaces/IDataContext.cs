using MeetingScheduler.Domain.Entities;

namespace MeetingScheduler.Application.Common.Interfaces;

public interface IDataContext
{
    User CreateUser(string name);

    Meeting CreateMeeting(DateTime startTime, DateTime endTime, List<int> participantIds);

    List<Meeting> GetMeetingsByUser(int userId);

    List<Meeting> GetMeetingsForUsers(DateTime earliestStart, DateTime latestEnd, List<int> participantIds);

    User? GetUserById(int userId);

    List<User> GetUsersByIds(List<int> userIds);
}