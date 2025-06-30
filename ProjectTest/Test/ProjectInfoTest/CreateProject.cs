using Microsoft.Playwright;
using ProjectTest.RequestModels;
using Shared.Helper;
using System.Net;
using System.Text.Json;

namespace ProjectTest.Test.TestProjectInfo
{
    [TestFixture]
    public class CreateProject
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
        [Test]
        public async Task PostProjectWithValidData()
        {
            ProjectRequest requestBody = new ProjectRequest()
            {
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                Description = "new project test",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };

            string jsonBody = JsonSerializer.Serialize(requestBody);
            TestContext.WriteLine($"Request Body: {jsonBody}");

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
            TestContext.WriteLine($"Response body: {await response.TextAsync()}");
        }

        [Test]
        public async Task PostProjectWithMissingName()
        {
            var requestBody = new ProjectRequest()
            {
                // name bị bỏ qua
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                Description = "new project test",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(requestBody);
            TestContext.WriteLine($"Request Body: {jsonBody}");

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            TestContext.WriteLine($"Response body: {await response.TextAsync()}");

        }
        [Test]
        public async Task PostProjectWithMissingDate()
        {
            var requestBody = new ProjectRequest()
            {
                // DueDate bị bỏ qua 
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                Description = "new project test",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(requestBody);
            TestContext.WriteLine($"Request Body: {jsonBody}");

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            TestContext.WriteLine($"Response body: {await response.TextAsync()}");
        }

        [Test]
        public async Task PostProjectWithMissingDescription()
        {
            var requestBody = new ProjectRequest()
            {
                // Description bị bỏ qua 
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(requestBody);
            TestContext.WriteLine($"Request Body: {jsonBody}");

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
            TestContext.WriteLine($"Response body: {await response.TextAsync()}");
        }
        [Test]
        public async Task PostProjectWithEmptyBody()
        {
            var requestBody = new ProjectRequest()
            {
                // body bị bỏ 
            };
            string jsonBody = JsonSerializer.Serialize(requestBody);
            TestContext.WriteLine($"Request Body: {jsonBody}");

            var response = await _context.PostAsync(requestUrl, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
                Data = jsonBody
            });
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            TestContext.WriteLine($"Response body: {await response.TextAsync()}");
        }
    }
}
