using Microsoft.Playwright;
using ProjectTest.Dto;
using System.Net;
using System.Text.Json;

namespace ProjectTest.TestProjectInfo
{
    public class DeleteProject
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _context;
        private string baseUrl = "https://localhost:7090";
        string requestUrl = "/api/projectinfos";

        [OneTimeSetUp]
        public async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _context = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = baseUrl,
                IgnoreHTTPSErrors = true,

            });
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            if (_context != null)
            {
                await _context.DisposeAsync();
            }
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }
        private async Task<ApiResponse<ProjectResponse>> CreateTestProject()
        {
            var createRequestBody = new ProjectRequest
            {
                Name = "project" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = DateTimeOffset.UtcNow.AddDays(30),
                Description = "project update description",
                ExpireDate = DateTimeOffset.UtcNow.AddDays(60)
            };
            var jsonBody = JsonSerializer.Serialize(createRequestBody);
            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });

            string responseBody = await response.TextAsync(); // Lấy body trước khi kiểm tra Ok

            if (!response.Ok)
            {
                TestContext.WriteLine($"----- LỖI TRONG CreateTestProject() -----");
                TestContext.WriteLine($"Mã trạng thái: {response.Status}");
                TestContext.WriteLine($"Response Body: {responseBody}");
                TestContext.WriteLine($"---------------------------------------");
                // đánh dấu là fail
                Assert.Fail($"API POST trả về lỗi {response.Status}");
            }

            // Nếu POST thành công, tiếp tục deserialize
            ApiResponse<ProjectResponse>? createdProject = JsonSerializer.Deserialize<ApiResponse<ProjectResponse>>(
                 responseBody,
                 new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.NotNull(createdProject, "Đối tượng dự án được tạo là null sau deserialize.");
            return createdProject;
        }

        [Test]
        public async Task DeleteProjectWithValidId()
        {
            ApiResponse<ProjectResponse> projectDelete = await CreateTestProject();
            string projectId = projectDelete.Data.Id;
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectId} để test xóa.");
            var response = await _context.DeleteAsync($"{requestUrl}/{projectId}");
            Assert.AreEqual(HttpStatusCode.NoContent, (HttpStatusCode)response.Status);
        }
        [Test]
        [TestCase("abcd1234")]
        public async Task DeleteProjectWithNonExistentId(string id)
        {
            var response = await _context.DeleteAsync($"{requestUrl}/{id}");
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
        }
        [Test]
        [TestCase("")]
        [TestCase(" ")]
        public async Task DeleteProjectWithInvalidId(string id)
        {
            string encodedId = Uri.EscapeDataString(id);
            var response = await _context.DeleteAsync($"{requestUrl}/{encodedId}");
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
        }
    }
}
