namespace AI.TaskProcessingPlatform.Domain.Common;
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; protected set; }

    public Guid? CreatedBy { get; protected set; }

    public Guid? UpdatedBy { get; protected set; }

    public void SetCreatedBy(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("CreatedBy cannot be empty.", nameof(userId));
        }

        CreatedBy = userId;
    }

    public void MarkUpdated(Guid? userId = null)
    {
        UpdatedAt = DateTime.UtcNow;

        if (!userId.HasValue)
        {
            return;
        }

        if (userId.Value == Guid.Empty)
        {
            throw new ArgumentException("UpdatedBy cannot be empty.", nameof(userId));
        }

        UpdatedBy = userId.Value;
    }
}
