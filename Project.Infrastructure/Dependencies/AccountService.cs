using Project.Application.Exceptions;
using Project.Application.Interfaces.Service;

namespace Project.Infrastructure.Dependencies
{
    public class AccountService : IAccountService
    {
        private readonly HttpClient _httpClient;
        public AccountService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsAccountExistAsync(string id)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/accounts/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
