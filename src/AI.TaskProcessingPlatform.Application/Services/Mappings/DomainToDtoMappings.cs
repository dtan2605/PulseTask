using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Application.DTOs.Users;
using AI.TaskProcessingPlatform.Domain.Entities;

namespace AI.TaskProcessingPlatform.Application.Services.Mappings;

public static class DomainToDtoMappings
{
    public static UserProfileDto ToUserProfileDto(this User user)
    {
        return new UserProfileDto(
            user.Id,
            user.Username,
            user.Email,
            user.Role,
            user.IsActive,
            user.CreatedAt,
            user.LastLoginAt);
    }

    public static TaskDetailsDto ToTaskDetailsDto(this TaskItem taskItem)
    {
        TaskResultDto? resultDto = null;
        if (taskItem.Result is not null)
        {
            resultDto = new TaskResultDto(
                taskItem.Result.OutputData,
                taskItem.Result.ModelName,
                taskItem.Result.TokensUsed,
                taskItem.Result.ProcessingTimeMs);
        }

        return new TaskDetailsDto(
            taskItem.Id,
            taskItem.UserId,
            taskItem.Type,
            taskItem.CustomTypeName,
            taskItem.Status,
            taskItem.InputData,
            taskItem.FailureReason,
            taskItem.CreatedAt,
            taskItem.StartedAt,
            taskItem.CompletedAt,
            resultDto);
    }

    public static TaskListItemDto ToTaskListItemDto(this TaskItem taskItem)
    {
        var outputPreview = taskItem.Result?.OutputData;
        if (!string.IsNullOrWhiteSpace(outputPreview) && outputPreview.Length > 160)
        {
            outputPreview = $"{outputPreview[..157]}...";
        }

        return new TaskListItemDto(
            taskItem.Id,
            taskItem.Type,
            taskItem.CustomTypeName,
            taskItem.Status,
            taskItem.InputData,
            outputPreview,
            taskItem.FailureReason,
            taskItem.CreatedAt,
            taskItem.CompletedAt);
    }
}
