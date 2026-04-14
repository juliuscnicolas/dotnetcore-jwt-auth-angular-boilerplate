using JwtAuthApi.Application.Abstractions.Persistence;
using MediatR;

namespace JwtAuthApi.Application.Features.Admin.GetUsers;

public class GetUsersQueryHandler(IApplicationUserRepository userRepository)
    : IRequestHandler<GetUsersQuery, IReadOnlyCollection<AdminUserResponse>>
{
    public async Task<IReadOnlyCollection<AdminUserResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);

        var results = new List<AdminUserResponse>(users.Count);

        foreach (var user in users)
        {
            results.Add(new AdminUserResponse(
                user.Id,
                user.Email,
                user.UserName,
                user.FullName,
                user.Roles));
        }

        return results;
    }
}