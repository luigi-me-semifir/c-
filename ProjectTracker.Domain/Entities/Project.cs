using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectTracker.Domain.Enums;
using ProjectTracker.Domain.Exceptions;
using TaskStatus = ProjectTracker.Domain.Enums.TaskStatus;

namespace ProjectTracker.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Budget { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private readonly List<TaskItem> _tasks = new();
    public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

    public Project()
    {
        CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }

    public void AddTask(TaskItem task)
    {
        if (task == null)
            throw new DomainException("Tâche ne peut pas être nulle.", "NULL_TASK");

        if (task.EstimatedHours > 16)
            throw new DomainException("Tâche trop longue, doit être découpée (max 16h).", "TASK_TOO_LONG");

        if (_tasks.Any(t => t.Id == task.Id))
            throw new DomainException("Tâche déjà ajoutée au projet.", "DUPLICATE_TASK");

        _tasks.Add(task);
    }

    public void RemoveTask(int taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task != null)
            _tasks.Remove(task);
    }

    public decimal GetProgress()
    {
        if (_tasks.Count == 0)
            return 0;

        var completedTasks = _tasks.Count(t => t.Status == TaskStatus.Done);
        return (completedTasks / (decimal)_tasks.Count) * 100;
    }

    public decimal GetVelocity()
    {
        if (_tasks.Count == 0)
            return 0;

        var daysElapsed = (DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc) - StartDate).TotalDays;
        if (daysElapsed <= 0)
            return 0;

        var completedHours = _tasks
            .Where(t => t.Status == TaskStatus.Done)
            .Sum(t => t.ActualHours ?? t.EstimatedHours);

        return completedHours / (decimal)daysElapsed;
    }

    public bool HasAnomalies()
    {
        return _tasks.Any(t => t.EstimatedHours > 16) ||
               _tasks.GroupBy(t => t.AssignedTo)
                     .Any(g => g.Sum(t => t.EstimatedHours) > 40);
    }

    public List<string> GetAnomalyMessages()
    {
        var messages = new List<string>();

        var longTasks = _tasks.Where(t => t.EstimatedHours > 16).ToList();
        if (longTasks.Any())
            messages.Add($"⚠️ {longTasks.Count} tâche(s) > 16h détectée(s).");

        var overallocated = _tasks
            .GroupBy(t => t.AssignedTo)
            .Where(g => g.Sum(t => t.EstimatedHours) > 40)
            .ToList();

        foreach (var group in overallocated)
            messages.Add($"⚠️ {group.Key} surchargée(e) : {group.Sum(t => t.EstimatedHours)}h planifiées.");

        return messages;
    }

    public void UpdateFromData(string name, string description, DateTime startDate, DateTime endDate, decimal budget)
    {
        Name = name;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        Budget = budget;
        UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }

    public void ChangeStatus(ProjectStatus newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
    }
}