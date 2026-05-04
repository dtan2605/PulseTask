using AI.TaskProcessingPlatform.Application.DTOs.Users;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Users.GetMyProfile;

public sealed record GetMyProfileQuery() : IRequest<UserProfileDto>;
