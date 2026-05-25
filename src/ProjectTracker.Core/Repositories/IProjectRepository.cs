using ProjectTracker.Core.Models;

namespace ProjectTracker.Core.Repositories;

public interface IProjectRepository
{
    Task<List<StudyProject>> GetAllAsync();
    Task<StudyProject?> GetByIdAsync(Guid id);
    Task AddAsync(StudyProject project);
    Task UpdateAsync(StudyProject project);
    Task DeleteAsync(Guid id);
}
