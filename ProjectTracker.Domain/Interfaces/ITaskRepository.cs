using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;
using TaskStatus = ProjectTracker.Domain.Enums.TaskStatus;
using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Domain.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(int id);
    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId);
    Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatus status);
    Task<IEnumerable<TaskItem>> GetByAssigneeAsync(string assignee);
    Task<IEnumerable<TaskItem>> GetPagedAsync(int pageNumber, int pageSize);
    Task<IEnumerable<TaskItem>> GetByProjectPagedAsync(int projectId, int pageNumber, int pageSize);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id);
    Task SaveChangesAsync();
}