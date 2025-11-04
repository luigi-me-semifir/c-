using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaskStatus = ProjectTracker.Domain.Enums.TaskStatus;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Domain.Validators;

public interface ITaskValidator
{
    void ValidateTaskCreation(string title, decimal estimatedHours, int projectId);
    void ValidateTaskStatusChange(TaskItem task, TaskStatus newStatus);
    void ValidateTaskCompletion(TaskItem task, decimal actualHours);
    void ValidateTaskAddition(Project project, TaskItem task);
}