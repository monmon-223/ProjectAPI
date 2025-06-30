using Microsoft.Playwright;
using ProjectTest.RequestModels;
using ProjectTest.ResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProjectTest.Test.ProjectTask
{
    [TestFixture]
    public class DeleteProjectTask
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _context;
        private string baseUrl = "https://localhost:7090";
        string requestUrl = "/api/projecttasks";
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
            // Đóng request context khi tất cả các test đã chạy xong
            if (_context != null)
            {
                await _context.DisposeAsync();
            }
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }

        private async Task<ProjectTaskResponse> CreateProjectTaskTest()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                Note = "Test" + Guid.NewGuid().ToString(),
                Status = "Preparing",
                DueDate = DateTime.Now,
                ExpireDate = DateTime.Now.AddDays(1),
                UserId = Guid.NewGuid().ToString(),
                ProjectId = Guid.NewGuid().ToString(),
            };
            string jsonBody = JsonSerializer.Serialize(request);
            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            string responseBody = await response.TextAsync();
            ApiResponse<ProjectTaskResponse>? createdProjectTask = JsonSerializer.Deserialize<ApiResponse<ProjectTaskResponse>>(
                  responseBody,
                  new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
             );

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
            // xóa project task
            return createdProjectTask.Data;
        }

        [Test]
        public async Task DeleteProjectTask_Successfull()
        {
           ProjectTaskResponse projectTask = await CreateProjectTaskTest();
           string projectTaskId = projectTask.Id;
           TestContext.WriteLine($"Đã tạo dự án với ID: {projectTaskId} để test xóa.");
           var response = await _context.DeleteAsync($"{requestUrl}/{projectTaskId}");
           TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
           TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");
           Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.NoContent));
        }

        [Test]
        public async Task DeleteProjectTask_NonExistentId()
        {
            string projectTaskId = "NonExistenId";
            TestContext.WriteLine($"Đã tạo dự án với ID: {projectTaskId} để test xóa.");
            var response = await _context.DeleteAsync($"{requestUrl}/{projectTaskId}");
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task DeleteProjectWithSpace()
        {
            string id = " ";
            string encodedId = Uri.EscapeDataString(id);
            var response = await _context.DeleteAsync($"{requestUrl}/{encodedId}");
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }
    }
}
