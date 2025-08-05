using MeetingScheduler.Application.Common.Dtos;
using MeetingScheduler.Domain.Entities;

namespace MeetingScheduler.Application.Common.Mappings;

public static class UserMapping
{
    public static UserDto ToUserDto(this User user)
    {
        return new UserDto(
            user.Id,
            user.Name
        );
    }

    public static IEnumerable<UserDto> ToUserDtos(this IEnumerable<User> users)
    {
        return users.Select(ToUserDto).ToList();
    }
}