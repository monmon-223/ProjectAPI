using Project.Application.Interfaces.Service;

namespace Project.Infrastructure.Dependencies
{
    public class DepartmentService : IDepartmentService
    {
        private readonly HttpClient _httpClient;

        public DepartmentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsDepartmentExistAsync(string Id)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/departments/{Id}");
            return response.IsSuccessStatusCode;
        }
    }
}
