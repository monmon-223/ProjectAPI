using Microsoft.Playwright;
using ProjectTest.RequestModels;
using ProjectTest.ResponseModels;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjectTest.Test.ProjectTask
{
    [TestFixture]
    public class CreateProjectTask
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
        private async Task DeleteProjectTask(string id)
        {
            var response = await _context.DeleteAsync($"{requestUrl}/{id}");
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.NoContent));
        }

        [Test]
        public async Task PostProjectTask_ReturnSuccessfull()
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
            DeleteProjectTask(createdProjectTask.Data.Id);
        }

        [Test]
        public async Task PostProjectTask_WithMissingName()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                // name bị bỏ qua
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

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task PostProjectTask_WithMissingDuaDate()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                Note = "Test" + Guid.NewGuid().ToString(),
                Status = "Preparing",
                // Duadate bị bỏ qua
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

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task PostProjectTask_WithMissingExpiredDate()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                Note = "Test" + Guid.NewGuid().ToString(),
                Status = "Preparing",
                DueDate = DateTime.Now,
                // expired bị bỏ qua
                UserId = Guid.NewGuid().ToString(),
                ProjectId = Guid.NewGuid().ToString(),
            };
            string jsonBody = JsonSerializer.Serialize(request);

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task PostProjectTask_WithMissingUserId()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                Note = "Test" + Guid.NewGuid().ToString(),
                Status = "Preparing",
                DueDate = DateTime.Now,
                ExpireDate = DateTime.Now.AddDays(1),
              // user id bị bỏ qua 
                ProjectId = Guid.NewGuid().ToString(),
            };
            string jsonBody = JsonSerializer.Serialize(request);

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task PostProjectTask_WithMissingProjectId()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                Note = "Test" + Guid.NewGuid().ToString(),
                Status = "Preparing",
                DueDate = DateTime.Now,
                ExpireDate = DateTime.Now.AddDays(1),
                UserId = Guid.NewGuid().ToString(),
               // project id bị bỏ qua 
            };
            string jsonBody = JsonSerializer.Serialize(request);

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task PostProjectTask_MissingStatus()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                Note = "Test" + Guid.NewGuid().ToString(),
               // status bị bỏ qua 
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

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task PostProjectTask_MissingNote()
        {
            ProjectTaskRequest request = new ProjectTaskRequest()
            {
                Name = "Test" + Guid.NewGuid().ToString(),
                // note bị bỏ qua 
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

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task PostProjectTask_WithEmptyBody()
        {
            ProjectTaskRequest requestBody = new ProjectTaskRequest()
            {
                // body bị bỏ 
            };
            string jsonBody = JsonSerializer.Serialize(requestBody);

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });

            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
        }
    }
}