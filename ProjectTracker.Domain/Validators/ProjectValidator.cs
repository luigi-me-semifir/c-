using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Exceptions;

namespace ProjectTracker.Domain.Validators;

public class ProjectValidator : IProjectValidator
{
    private const decimal MinBudget = 0;
    private const int MaxProjectNameLength = 200;
    private const int MinProjectNameLength = 3;
    private static readonly TimeSpan MaxProjectDuration = TimeSpan.FromDays(1825); // 5 ans

    public void ValidateProjectCreation(string name, DateTime startDate, DateTime endDate, decimal budget)
    {
        var errors = new Dictionary<string, string[]>();

        // Nom
        if (string.IsNullOrWhiteSpace(name))
            errors["Name"] = new[] { "Le nom du projet est requis." };
        else if (name.Length < MinProjectNameLength || name.Length > MaxProjectNameLength)
            errors["Name"] = new[] { $"Le nom doit contenir entre {MinProjectNameLength} et {MaxProjectNameLength} caractères." };

        // Dates
        if (startDate == default)
            errors["StartDate"] = new[] { "La date de début est requise." };

        if (endDate == default)
            errors["EndDate"] = new[] { "La date de fin est requise." };

        if (startDate != default && endDate != default && endDate <= startDate)
            errors["EndDate"] = new[] { "La date de fin doit être après la date de début." };

        if (startDate != default && endDate != default && (endDate - startDate) > MaxProjectDuration)
            errors["Duration"] = new[] { "La durée du projet ne peut pas dépasser 5 ans." };

        // Budget
        if (budget < MinBudget)
            errors["Budget"] = new[] { "Le budget doit être positif." };

        if (errors.Any())
            throw new ValidationException(errors);
    }

    public void ValidateProjectUpdate(Project project)
    {
        if (project == null)
            throw new DomainException("Le projet ne peut pas être nul.", "NULL_PROJECT");

        ValidateProjectCreation(project.Name, project.StartDate, project.EndDate, project.Budget);
    }

    public void ValidateTaskAddition(Project project, TaskItem task)
    {
        if (project == null)
            throw new DomainException("Le projet ne peut pas être nul.", "NULL_PROJECT");

        if (task == null)
            throw new DomainException("La tâche ne peut pas être nulle.", "NULL_TASK");

        if (task.EstimatedHours > 16)
            throw new DomainException("Tâche trop longue, doit être découpée (max 16h).", "TASK_TOO_LONG");

        var overallocation = project.Tasks.GroupBy(t => t.AssignedTo)
            .Where(g => g.Key == task.AssignedTo && g.Sum(t => t.EstimatedHours) + task.EstimatedHours > 40)
            .FirstOrDefault();

        if (overallocation != null)
            throw new DomainException(
                $"{task.AssignedTo} serait surchargé(e) : {overallocation.Sum(t => t.EstimatedHours) + task.EstimatedHours}h planifiées.",
                "OVERALLOCATION");
    }
}