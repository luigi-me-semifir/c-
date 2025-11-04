using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjectTracker.Application.DTOs;

namespace ProjectTracker.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectDto?> GetProjectAsync(int id);
    Task<PagedResult<ProjectDto>> GetAllProjectsAsync(int pageNumber = 1, int pageSize = 10);
    Task<PagedResult<ProjectDto>> GetProjectsByStatusAsync(string status, int pageNumber = 1, int pageSize = 10);
    Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto);
    Task<ProjectDto> UpdateProjectAsync(int id, CreateProjectDto dto);
    Task DeleteProjectAsync(int id);
    Task<IEnumerable<string>> GetProjectAnomaliesAsync(int projectId);
}