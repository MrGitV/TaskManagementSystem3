using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Services
{
    // Interface for project CRUD.
    public interface IProjectService
    {
        Task<List<ProjectResponse>> GetAllProjectsAsync(int pageNumber, int pageSize);
        Task<bool> CreateProjectAsync(CreateProjectRequest request);
        Task<bool> DeleteProjectAsync(int projectId);
    }
}