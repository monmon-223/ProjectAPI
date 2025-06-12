using Project.Application.Interfaces.Service;

namespace Project.Infrastructure.Dependencies
{
    public class UserInfoService : IUserInfoService
    {
        private readonly HttpClient _httpClient;
        public UserInfoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsUserInfoExistAsync(string id)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/userprofile/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
