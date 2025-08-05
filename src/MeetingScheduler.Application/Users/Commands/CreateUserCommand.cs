using Mediator;
using MeetingScheduler.Application.Common.Dtos;
using MeetingScheduler.Application.Common.Interfaces;
using MeetingScheduler.Application.Common.Mappings;

namespace MeetingScheduler.Application.Users.Commands;

public record CreateUserCommand(string Name) : IRequest<UserDto>;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IDataContext _context;

    public CreateUserHandler(IDataContext context)
    {
        _context = context;
    }

    public async ValueTask<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = _context.CreateUser(request.Name);

        return user.ToUserDto();
    }
}