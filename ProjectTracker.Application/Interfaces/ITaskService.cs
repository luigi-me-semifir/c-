using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjectTracker.Application.DTOs;

namespace ProjectTracker.Application.Interfaces;

public interface ITaskService
{
    Task<TaskDto?> GetTaskAsync(int id);
    Task<PagedResult<TaskDto>> GetTasksByProjectAsync(int projectId, int pageNumber = 1, int pageSize = 10);
    Task<PagedResult<TaskDto>> GetTasksByStatusAsync(string status, int pageNumber = 1, int pageSize = 10);
    Task<PagedResult<TaskDto>> GetTasksByAssigneeAsync(string assignee, int pageNumber = 1, int pageSize = 10);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto);
    Task<TaskDto> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto dto);
    Task DeleteTaskAsync(int id);
}