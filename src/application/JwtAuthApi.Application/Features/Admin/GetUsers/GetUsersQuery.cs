using MediatR;

namespace JwtAuthApi.Application.Features.Admin.GetUsers;

public sealed record GetUsersQuery : IRequest<IReadOnlyCollection<AdminUserResponse>>;