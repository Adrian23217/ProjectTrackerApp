using ProjectTracker.Core.Models;
using ProjectTracker.Core.Repositories;

namespace ProjectTracker.Core.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repository;

    public ProjectService(IProjectRepository repository)
    {
        _repository = repository;
    }

    public Task<List<StudyProject>> GetAllAsync() => _repository.GetAllAsync();

    public Task<StudyProject?> GetByIdAsync(Guid id) => _repository.GetByIdAsync(id);

    public async Task<StudyProject> CreateAsync(StudyProject project)
    {
        if (string.IsNullOrWhiteSpace(project.Title))
        {
            throw new ArgumentException("Название проекта обязательно.");
        }

        if (string.IsNullOrWhiteSpace(project.StudentName))
        {
            throw new ArgumentException("Имя студента обязательно.");
        }

        await _repository.AddAsync(project);
        return project;
    }

    public async Task<bool> UpdateAsync(Guid id, StudyProject project)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        project.Id = id;
        await _repository.UpdateAsync(project);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, ProjectStatus status)
    {
        var project = await _repository.GetByIdAsync(id);
        if (project is null)
        {
            return false;
        }

        project.ChangeStatus(status);
        await _repository.UpdateAsync(project);
        return true;
    }
}
