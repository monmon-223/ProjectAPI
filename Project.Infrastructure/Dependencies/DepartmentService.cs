using Microsoft.AspNetCore.Http;
using Project.Application.Common;
using Project.Application.Interfaces.Service;
using Shared.Contracts;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Project.Infrastructure.Dependencies
{
    public class DepartmentService : IDepartmentService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DepartmentService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> IsDepartmentExistAsync(string Id)
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));
            }
            HttpResponseMessage response = await _httpClient.GetAsync($"/api/departments/{Id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            // KHUYẾN NGHỊ: Tạo HttpRequestMessage để đặt header cho riêng request này.
            // Điều này quan trọng để tránh rò rỉ token và vấn đề về an toàn luồng
            // khi HttpClient được tái sử dụng.
            var request = new HttpRequestMessage(HttpMethod.Get, $"/api/departmentbyuserid");

            var authorizationHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();

            if (!string.IsNullOrWhiteSpace(authorizationHeader) && authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var token = authorizationHeader.Substring("Bearer ".Length);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            // else: Nếu không có token hoặc token không hợp lệ, request sẽ được gửi mà không có header Authorization.
            // API có thể trả về 401 Unauthorized trong trường hợp này.

            try
            {
                // Gửi HttpRequestMessage đã cấu hình
                HttpResponseMessage response = await _httpClient.SendAsync(request);

                // Kiểm tra mã trạng thái HTTP trước khi cố gắng deserialize
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"API call to '/api/departmentbyuserid' failed with status code: {response.StatusCode}");
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error details: {errorContent}");
                    return new List<DepartmentDTO>(); // Trả về danh sách rỗng khi API báo lỗi
                }

                var content = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<DepartmentDTO>>>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true 
                });
                return apiResponse?.Data ?? new List<DepartmentDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Một lỗi không mong muốn đã xảy ra: {ex.Message}");
                return new List<DepartmentDTO>();
            }
        }
    }
}