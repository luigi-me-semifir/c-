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

namespace ProjectTracker.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IProjectValidator _validator;

    public ProjectService(IUnitOfWork unitOfWork, IMapper mapper, IProjectValidator validator)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<ProjectDto?> GetProjectAsync(int id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);
        if (project == null)
            throw new NotFoundException("Project", id);

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<PagedResult<ProjectDto>> GetAllProjectsAsync(int pageNumber = 1, int pageSize = 10)
    {
        var projects = await _unitOfWork.Projects.GetPagedAsync(pageNumber, pageSize);
        var allProjects = await _unitOfWork.Projects.GetAllAsync();

        return new PagedResult<ProjectDto>
        {
            Items = _mapper.Map<IEnumerable<ProjectDto>>(projects),
            TotalCount = allProjects.Count(),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<ProjectDto>> GetProjectsByStatusAsync(string status, int pageNumber = 1, int pageSize = 10)
    {
        if (!Enum.TryParse<ProjectStatus>(status, true, out var projectStatus))
            throw new ValidationException("Statut de projet invalide.");

        var projects = await _unitOfWork.Projects.GetByStatusAsync(projectStatus);
        var pagedProjects = projects
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        return new PagedResult<ProjectDto>
        {
            Items = _mapper.Map<IEnumerable<ProjectDto>>(pagedProjects),
            TotalCount = projects.Count(),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
    {
        _validator.ValidateProjectCreation(dto.Name, dto.StartDate, dto.EndDate, dto.Budget);

        var project = _mapper.Map<Project>(dto);
        await _unitOfWork.Projects.AddAsync(project);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<ProjectDto> UpdateProjectAsync(int id, CreateProjectDto dto)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id)
            ?? throw new NotFoundException("Project", id);

        _validator.ValidateProjectUpdate(project);

        project.UpdateFromData(dto.Name, dto.Description, dto.StartDate, dto.EndDate, dto.Budget);
        await _unitOfWork.Projects.UpdateAsync(project);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task DeleteProjectAsync(int id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id)
            ?? throw new NotFoundException("Project", id);

        await _unitOfWork.Projects.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<string>> GetProjectAnomaliesAsync(int projectId)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId)
            ?? throw new NotFoundException("Project", projectId);

        return project.GetAnomalyMessages();
    }
}