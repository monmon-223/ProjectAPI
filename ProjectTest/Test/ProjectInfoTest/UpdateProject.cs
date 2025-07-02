using Microsoft.Playwright;
using ProjectTest.RequestModels;
using ProjectTest.ResponseModels;
using Shared.Helper;
using System.Net;
using System.Text.Json;

namespace ProjectTest.Test.TestProjectInfo
{
    public class UpdateProject
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _context;
        private string baseUrl = "https://localhost:7090";
        string requestUrl = "/api/projectinfos";
        [OneTimeSetUp]
        public async Task Setup()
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
        public async Task PutProjectWithValidData()
        {
            ApiResponse<ProjectResponse> projectToUpdate = await CreateTestProject();
            string projectId = projectToUpdate.Data.Id;
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectId} để test cập nhật.");
            var updateRequestBody = new ProjectRequest
            {
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                Description = "project after update description",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(updateRequestBody);
            var response = await _context.PutAsync($"{requestUrl}/{projectId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        public async Task PutProjectWithEmptyName()
        {
            ApiResponse<ProjectResponse> projectToUpdate = await CreateTestProject();
            string projectId = projectToUpdate.Data.Id;
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectId} để test cập nhật.");
            var updateRequestBody = new ProjectRequest
            {
                // Name bị bỏ trống
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                Description = "project after update description",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(updateRequestBody);
            var response = await _context.PutAsync($"{requestUrl}/{projectId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        public async Task PutProjectWithDueDateInPast()
        {
            ApiResponse<ProjectResponse> projectToUpdate = await CreateTestProject();
            string projectId = projectToUpdate.Data.Id;
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectId} để test cập nhật.");
            var updateRequestBody = new ProjectRequest
            {
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(-5),
                Description = "project after update description",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(updateRequestBody);
            var response = await _context.PutAsync($"{requestUrl}/{projectId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        public async Task PutProjectWithNonExistentId()
        {
            string nonExistentId = "abcd1234";
            var updateRequestBody = new ProjectRequest
            {
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(10),
                Description = "project after update description",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(updateRequestBody);
            var response = await _context.PutAsync($"{requestUrl}/{nonExistentId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        public async Task PutProjectWithEmptyBody()
        {
            ApiResponse<ProjectResponse> projectToUpdate = await CreateTestProject();
            string projectId = projectToUpdate.Data.Id;
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectId} để test cập nhật.");
            var updateRequestBody = new ProjectRequest
            {

            };
            string jsonBody = JsonSerializer.Serialize(updateRequestBody);
            var response = await _context.PutAsync($"{requestUrl}/{projectId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        public async Task PutProjectWithLongName()
        {
            ApiResponse<ProjectResponse> projectToUpdate = await CreateTestProject();
            string projectId = projectToUpdate.Data.Id;
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectId} để test cập nhật.");
            var updateRequestBody = new ProjectRequest
            {
                Name = "test update project invalid name" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                Description = "project after update description",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(updateRequestBody);
            var response = await _context.PutAsync($"{requestUrl}/{projectId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
    }
}
