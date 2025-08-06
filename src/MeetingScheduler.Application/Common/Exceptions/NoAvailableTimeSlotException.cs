namespace MeetingScheduler.Application.Common.Exceptions;

public class NoAvailableTimeSlotException(string message) : Exception(message)
{
}