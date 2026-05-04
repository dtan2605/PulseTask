using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Configurations;

public class TaskResultConfiguration : IEntityTypeConfiguration<TaskResult>
{
    public void Configure(EntityTypeBuilder<TaskResult> builder)
    {
        builder.ToTable("TaskResults");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TaskItemId)
            .IsRequired();

        builder.Property(x => x.OutputData)
            .IsRequired()
            .HasMaxLength(TaskConstants.MaxTaskOutputLength);

        builder.Property(x => x.ModelName)
            .HasMaxLength(100);

        builder.Property(x => x.TokensUsed);
        builder.Property(x => x.ProcessingTimeMs);

        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt);
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.UpdatedBy);

        builder.HasIndex(x => x.TaskItemId)
            .IsUnique();
    }
}
