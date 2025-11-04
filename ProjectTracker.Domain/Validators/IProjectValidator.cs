using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Domain.Validators;

public interface IProjectValidator
{
    void ValidateProjectCreation(string name, DateTime startDate, DateTime endDate, decimal budget);
    void ValidateProjectUpdate(Project project);
    void ValidateTaskAddition(Project project, TaskItem task);
}