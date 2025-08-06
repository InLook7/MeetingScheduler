using MeetingScheduler.Domain.Entities;
using MeetingScheduler.Application.Common.Interfaces;

namespace MeetingScheduler.Infrastructure.Persistence;

public class DataContext : IDataContext
{
    private readonly ICollection<User> _users = [];
    private readonly ICollection<Meeting> _meetings = [];

    private int _nextUserId = 1;
    private int _nextMeetingId = 1;

    public User CreateUser(string name)
    {
        var user = new User
        {
            Id = _nextUserId++,
            Name = name
        };

        _users.Add(user);

        return user;
    }

    public Meeting CreateMeeting(DateTime startTime, DateTime endTime, List<int> participantIds)
    {
        var meeting = new Meeting
        {
            Id = _nextMeetingId++,
            StartTime = startTime,
            EndTime = endTime,
            ParticipantIds = participantIds
        };

        _meetings.Add(meeting);

        return meeting;
    }

    public List<Meeting> GetMeetingsByUser(int userId)
    {
        return _meetings
            .Where(m => m.ParticipantIds.Contains(userId))
            .ToList();
    }

    public List<Meeting> GetMeetingsForUsers(DateTime earliestStart, DateTime latestEnd, List<int> participantIds)
    {
        return _meetings
            .Where(m => m.ParticipantIds.Any(id => participantIds.Contains(id))
                && m.EndTime > earliestStart
                && m.StartTime < latestEnd)
            .OrderBy(m => m.StartTime)
            .ToList();
    }

    public User? GetUserById(int userId)
    {
        return _users.FirstOrDefault(u => u.Id == userId);
    }

    public List<User> GetUsersByIds(List<int> userIds)
    {
        return _users
            .Where(u => userIds.Contains(u.Id))
            .ToList();
    }
}