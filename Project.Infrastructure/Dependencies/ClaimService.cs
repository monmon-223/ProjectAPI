using Microsoft.AspNetCore.Http;
using Project.Application.Interfaces.Service;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Project.Infrastructure.Dependencies
{
    public class ClaimService : IClaimService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ClaimService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<string>> GetUserClaims()
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
            }
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/claimbyrole");
            return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
        }
    }
}
