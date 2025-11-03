using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TaskManagementWinUI.DTOs;
using TaskManagementWinUI.Services.Interfaces;

namespace TaskManagementWinUI.Services
{
    // A service for interacting with the projects API endpoint.
    public class ProjectService(HttpClient client) : IProjectService
    {
        private readonly HttpClient _client = client;

        // Retrieves all projects from the API.
        public async Task<List<ProjectDto>> GetAllProjectsAsync()
        {
            var response = await _client.GetAsync("/api/projects");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ProjectDto>>(json) ?? [];
        }
    }
}