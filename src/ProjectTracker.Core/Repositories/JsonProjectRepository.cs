using System.Text.Json;
using System.Text.Json.Serialization;
using ProjectTracker.Core.Models;

namespace ProjectTracker.Core.Repositories;

public class JsonProjectRepository : IProjectRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonProjectRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<StudyProject>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        var json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<StudyProject>>(json, _options) ?? [];
    }

    public async Task<StudyProject?> GetByIdAsync(Guid id)
    {
        var projects = await GetAllAsync();
        return projects.FirstOrDefault(x => x.Id == id);
    }

    public async Task AddAsync(StudyProject project)
    {
        var projects = await GetAllAsync();
        projects.Add(project);
        await SaveAllAsync(projects);
    }

    public async Task UpdateAsync(StudyProject project)
    {
        var projects = await GetAllAsync();
        var index = projects.FindIndex(x => x.Id == project.Id);
        if (index >= 0)
        {
            projects[index] = project;
            await SaveAllAsync(projects);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var projects = await GetAllAsync();
        projects.RemoveAll(x => x.Id == id);
        await SaveAllAsync(projects);
    }

    private async Task SaveAllAsync(List<StudyProject> projects)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(projects, _options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}
