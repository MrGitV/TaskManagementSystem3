using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;

namespace TaskManagementWinUI.Services.Interfaces
{
    // Defines the contract for a service that manages projects.
    public interface IProjectService
    {
        Task<List<ProjectDto>> GetAllProjectsAsync();
    }
}