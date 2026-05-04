using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.InputData)
            .IsRequired()
            .HasMaxLength(TaskConstants.MaxTaskInputLength);

        builder.Property(x => x.OutputData)
            .HasMaxLength(TaskConstants.MaxTaskOutputLength);

        builder.Property(x => x.FailureReason)
            .HasMaxLength(TaskConstants.MaxFailureReasonLength);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CustomTypeName)
            .HasMaxLength(TaskConstants.MaxCustomTaskTypeNameLength);

        builder.Property(x => x.StartedAt);
        builder.Property(x => x.CompletedAt);

        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt);
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);

        builder.HasIndex(x => new { x.UserId, x.CreatedAt });
        builder.HasIndex(x => new { x.UserId, x.Status });

        builder.HasOne(x => x.Result)
            .WithOne()
            .HasForeignKey<TaskResult>(x => x.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
