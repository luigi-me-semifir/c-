using ProjectTracker.Domain.Enums;
using ProjectTracker.Domain.Exceptions;
using TaskStatus = ProjectTracker.Domain.Enums.TaskStatus;

namespace ProjectTracker.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.TODO;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public string AssignedTo { get; set; } = "Unassigned";
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public TaskItem()
    {
        CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }

    public void MarkAsInProgress()
    {
        if (Status != TaskStatus.TODO && Status != TaskStatus.Blocked)
            throw new DomainException($"Impossible de démarrer une tâche au statut '{Status}'.", "INVALID_STATUS_TRANSITION");

        Status = TaskStatus.InProgress;
        UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }

    public void MarkAsCompleted(decimal actualHours)
    {
        if (Status == TaskStatus.Done)
            throw new DomainException("Tâche déjà complétée.", "ALREADY_COMPLETED");

        if (actualHours < 0)
            throw new DomainException("Les heures ne peuvent pas être négatives.", "NEGATIVE_HOURS");

        Status = TaskStatus.Done;
        ActualHours = actualHours;
        CompletedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
        UpdatedAt = CompletedAt;
    }

    public void MarkAsBlocked(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Motif de blocage requis.", "MISSING_BLOCK_REASON");

        Status = TaskStatus.Blocked;
        UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }

    public bool IsOvertime()
    {
        return ActualHours.HasValue && ActualHours > EstimatedHours;
    }

    public void UpdateFromData(string title, string description, decimal estimatedHours, TaskPriority priority, string assignedTo)
    {
        Title = title;
        Description = description;
        EstimatedHours = estimatedHours;
        Priority = priority;
        AssignedTo = assignedTo;
        UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }
}