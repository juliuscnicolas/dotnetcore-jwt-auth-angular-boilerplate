using MediatR;

namespace JwtAuthApi.Application.Features.Auth.Profile;

public sealed record GetCurrentUserQuery : IRequest<UserProfileResponse>;