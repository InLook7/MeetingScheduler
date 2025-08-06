using Xunit;
using NSubstitute;
using MeetingScheduler.Application.Common.Interfaces;
using MeetingScheduler.Application.Meetings.Commands;
using MeetingScheduler.Application.Common.Exceptions;
using MeetingScheduler.Domain.Entities;

namespace MeetingScheduler.Application.UnitTests.Meetings;

public class CreateMeetingTests
{
    private readonly IDataContext _dataContext;
    private readonly CreateMeetingHandler _handler;

    public CreateMeetingTests()
    {
        _dataContext = Substitute.For<IDataContext>();
        _handler = new CreateMeetingHandler(_dataContext);
    }

    [Fact]
    public async Task CreateMeeting_WhenTimeSlotIsAvailable_ReturnsMeetingDto()
    {
        // Arrange
        var participantIds = new List<int> { 1, 2 };
        var earliest = DateTime.Today.AddHours(9);
        var latest = DateTime.Today.AddHours(17);
        var duration = 60;

        _dataContext.GetUsersByIds(participantIds).Returns(new List<User>
        {
            new() { Id = 1 },
            new() { Id = 2 }
        });

        _dataContext.GetMeetingsForUsers(earliest, latest, participantIds)
            .Returns(new List<Meeting>());

        var createdMeeting = new Meeting
        {
            Id = 1,
            StartTime = earliest,
            EndTime = earliest.AddMinutes(duration),
            ParticipantIds = participantIds
        };

        _dataContext.CreateMeeting(earliest, earliest.AddMinutes(duration), participantIds)
            .Returns(createdMeeting);

        // Act
        var result = await _handler.Handle(new CreateMeetingCommand(
            duration, earliest, latest, participantIds), CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdMeeting.StartTime, result.StartTime);
        Assert.Equal(createdMeeting.EndTime, result.EndTime);
        Assert.Equal(participantIds, result.ParticipantIds);
    }

    [Fact]
    public async Task CreateMeeting_WhenAnyParticipantIsMissing_ThrowValidationException()
    {
        // Arrange
        var participantIds = new List<int> { 1, 2 };

        _dataContext.GetUsersByIds(participantIds)
            .Returns(new List<User> { new() { Id = 1 } });

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() =>
            _handler.Handle(new CreateMeetingCommand(
                DurationMinutes: 30,
                EarliestStart: DateTime.Today,
                LatestEnd: DateTime.Today.AddHours(1),
                ParticipantIds: participantIds),
            CancellationToken.None).AsTask());
    }

    [Fact]
    public async Task CreateMeeting_WhenNoSlotIsAvailable_ThrowNoAvailableTimeSlotException()
    {
        // Arrange
        var participantIds = new List<int> { 1, 2 };
        var earliest = DateTime.Today.AddHours(9);
        var latest = DateTime.Today.AddHours(10);
        var duration = 60;

        _dataContext.GetUsersByIds(participantIds).Returns(new List<User>
        {
            new() { Id = 1 },
            new() { Id = 2 }
        });

        _dataContext.GetMeetingsForUsers(earliest, latest, participantIds).Returns(new List<Meeting>
        {
            new() { StartTime = earliest, EndTime = latest }
        });

        // Act & Assert
        await Assert.ThrowsAsync<NoAvailableTimeSlotException>(() =>
            _handler.Handle(new CreateMeetingCommand(
                DurationMinutes: duration,
                EarliestStart: earliest,
                LatestEnd: latest,
                ParticipantIds: participantIds
            ), CancellationToken.None).AsTask());
    }
}