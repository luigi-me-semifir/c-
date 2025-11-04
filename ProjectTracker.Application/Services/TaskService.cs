using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using ProjectTracker.Application.DTOs;
using ProjectTracker.Application.Interfaces;
using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;
using ProjectTracker.Domain.Exceptions;
using ProjectTracker.Domain.Interfaces;
using ProjectTracker.Domain.Validators;
using TaskStatus = ProjectTracker.Domain.Enums.TaskStatus;

namespace ProjectTracker.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITaskValidator _validator;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper, ITaskValidator validator)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<TaskDto?> GetTaskAsync(int id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id)
            ?? throw new NotFoundException("Task", id);

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<PagedResult<TaskDto>> GetTasksByProjectAsync(int projectId, int pageNumber = 1, int pageSize = 10)
    {
        var tasks = await _unitOfWork.Tasks.GetByProjectPagedAsync(projectId, pageNumber, pageSize);
        var allTasks = await _unitOfWork.Tasks.GetByProjectIdAsync(projectId);

        return new PagedResult<TaskDto>
        {
            Items = _mapper.Map<IEnumerable<TaskDto>>(tasks),
            TotalCount = allTasks.Count(),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<TaskDto>> GetTasksByStatusAsync(string status, int pageNumber = 1, int pageSize = 10)
    {
        if (!Enum.TryParse<TaskStatus>(status, true, out var taskStatus))
            throw new ValidationException("Statut de tâche invalide.");

        var tasks = await _unitOfWork.Tasks.GetByStatusAsync(taskStatus);
        var pagedTasks = tasks
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        return new PagedResult<TaskDto>
        {
            Items = _mapper.Map<IEnumerable<TaskDto>>(pagedTasks),
            TotalCount = tasks.Count(),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<TaskDto>> GetTasksByAssigneeAsync(string assignee, int pageNumber = 1, int pageSize = 10)
    {
        var tasks = await _unitOfWork.Tasks.GetByAssigneeAsync(assignee);
        var pagedTasks = tasks
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        return new PagedResult<TaskDto>
        {
            Items = _mapper.Map<IEnumerable<TaskDto>>(pagedTasks),
            TotalCount = tasks.Count(),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
    {
        _validator.ValidateTaskCreation(dto.Title, dto.EstimatedHours, dto.ProjectId);

        var project = await _unitOfWork.Projects.GetByIdAsync(dto.ProjectId)
            ?? throw new NotFoundException("Project", dto.ProjectId);

        var task = _mapper.Map<TaskItem>(dto);

        if (!Enum.TryParse<TaskPriority>(dto.Priority, true, out var priority))
            priority = TaskPriority.Medium;

        task.Priority = priority;

        _validator.ValidateTaskAddition(project, task);

        await _unitOfWork.Tasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task<TaskDto> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto dto)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(taskId)
            ?? throw new NotFoundException("Task", taskId);

        if (!Enum.TryParse<ProjectTracker.Domain.Enums.TaskStatus>(dto.Status, true, out var newStatus))
            throw new ValidationException("Statut de tâche invalide.");

        _validator.ValidateTaskStatusChange(task, newStatus);

        if (newStatus == ProjectTracker.Domain.Enums.TaskStatus.Done)
        {
            _validator.ValidateTaskCompletion(task, dto.ActualHours ?? 0);
            task.MarkAsCompleted(dto.ActualHours ?? 0);
        }
        else if (newStatus == ProjectTracker.Domain.Enums.TaskStatus.InProgress)
        {
            task.MarkAsInProgress();
        }
        else if (newStatus == ProjectTracker.Domain.Enums.TaskStatus.Blocked)
        {
            if (string.IsNullOrWhiteSpace(dto.BlockedReason))
                throw new ValidationException("Un motif de blocage est requis.");
            task.MarkAsBlocked(dto.BlockedReason);
        }

        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TaskDto>(task);
    }

    public async Task DeleteTaskAsync(int id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id)
            ?? throw new NotFoundException("Task", id);

        await _unitOfWork.Tasks.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}