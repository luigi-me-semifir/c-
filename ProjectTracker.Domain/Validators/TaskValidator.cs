using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;
using ProjectTracker.Domain.Exceptions;
using TaskStatus = ProjectTracker.Domain.Enums.TaskStatus;

namespace ProjectTracker.Domain.Validators;

public class TaskValidator : ITaskValidator
{
    private const decimal MinEstimatedHours = 0.5m;
    private const decimal MaxEstimatedHours = 16m;
    private const int MaxTitleLength = 200;
    private const int MinTitleLength = 3;

    public void ValidateTaskCreation(string title, decimal estimatedHours, int projectId)
    {
        var errors = new Dictionary<string, string[]>();

        // Titre
        if (string.IsNullOrWhiteSpace(title))
            errors["Title"] = new[] { "Le titre de la tâche est requis." };
        else if (title.Length < MinTitleLength || title.Length > MaxTitleLength)
            errors["Title"] = new[] { $"Le titre doit contenir entre {MinTitleLength} et {MaxTitleLength} caractères." };

        // Heures estimées
        if (estimatedHours < MinEstimatedHours || estimatedHours > MaxEstimatedHours)
            errors["EstimatedHours"] = new[] { $"Les heures estimées doivent être entre {MinEstimatedHours} et {MaxEstimatedHours}." };

        // ID Projet
        if (projectId <= 0)
            errors["ProjectId"] = new[] { "L'ID du projet doit être valide." };

        if (errors.Any())
            throw new ValidationException(errors);
    }

    public void ValidateTaskStatusChange(TaskItem task, TaskStatus newStatus)
    {
        if (task == null)
            throw new DomainException("La tâche ne peut pas être nulle.", "NULL_TASK");

        var validTransitions = new Dictionary<TaskStatus, TaskStatus[]>
        {
            { TaskStatus.TODO, new[] { TaskStatus.InProgress, TaskStatus.Blocked } },
            { TaskStatus.InProgress, new[] { TaskStatus.Done, TaskStatus.Blocked, TaskStatus.TODO } },
            { TaskStatus.Blocked, new[] { TaskStatus.InProgress, TaskStatus.TODO } },
            { TaskStatus.Done, Array.Empty<TaskStatus>() } // Tâche terminée = immutable
        };

        if (!validTransitions.TryGetValue(task.Status, out var allowed) || !allowed.Contains(newStatus))
        {
            throw new DomainException(
                $"Transition de '{task.Status}' vers '{newStatus}' non autorisée.",
                "INVALID_STATE_TRANSITION");
        }
    }

    public void ValidateTaskCompletion(TaskItem task, decimal actualHours)
    {
        if (task == null)
            throw new DomainException("La tâche ne peut pas être nulle.", "NULL_TASK");

        if (actualHours < 0)
            throw new DomainException("Les heures réelles ne peuvent pas être négatives.", "NEGATIVE_HOURS");

        if (task.Status == TaskStatus.Done)
            throw new DomainException("Tâche déjà complétée.", "ALREADY_COMPLETED");
    }

    public void ValidateTaskAddition(Project project, TaskItem task)
    {
        if (project == null)
            throw new DomainException("Le projet ne peut pas être nul.", "NULL_PROJECT");

        if (task == null)
            throw new DomainException("La tâche ne peut pas être nulle.", "NULL_TASK");

        if (task.EstimatedHours > MaxEstimatedHours)
            throw new DomainException(
                $"Tâche trop longue, doit être découpée (max {MaxEstimatedHours}h).",
                "TASK_TOO_LONG");

        var overallocation = project.Tasks
            .GroupBy(t => t.AssignedTo)
            .Where(g => g.Key == task.AssignedTo && g.Sum(t => t.EstimatedHours) + task.EstimatedHours > 40)
            .FirstOrDefault();

        if (overallocation != null)
            throw new DomainException(
                $"{task.AssignedTo} serait surchargé(e) : {overallocation.Sum(t => t.EstimatedHours) + task.EstimatedHours}h planifiées.",
                "OVERALLOCATION");
    }


}