using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjectTracker.Domain.Interfaces;
using ProjectTracker.Infrastructure.Persistence.Repository;

namespace ProjectTracker.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProjectDbContext _context;
    private IProjectRepository? _projectRepository;
    private ITaskRepository? _taskRepository;

    public UnitOfWork(ProjectDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IProjectRepository Projects
    {
        get
        {
            _projectRepository ??= new ProjectRepository(_context);
            return _projectRepository;
        }
    }

    public ITaskRepository Tasks
    {
        get
        {
            _taskRepository ??= new TaskRepository(_context);
            return _taskRepository;
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}