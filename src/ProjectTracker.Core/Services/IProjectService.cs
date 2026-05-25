using ProjectTracker.Core.Models;

namespace ProjectTracker.Core.Services;

public interface IProjectService
{
    Task<List<StudyProject>> GetAllAsync();
    Task<StudyProject?> GetByIdAsync(Guid id);
    Task<StudyProject> CreateAsync(StudyProject project);
    Task<bool> UpdateAsync(Guid id, StudyProject project);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ChangeStatusAsync(Guid id, ProjectStatus status);
}
