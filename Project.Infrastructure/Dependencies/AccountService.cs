using Microsoft.AspNetCore.Http;
using Project.Application.Interfaces.Service;
using System.Net.Http.Headers;

namespace Project.Infrastructure.Dependencies
{
    public class AccountService : IAccountService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AccountService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> IsAccountExistAsync(string id)
        {
            // Lấy token từ request hiện tại
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
            }
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/accounts/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
