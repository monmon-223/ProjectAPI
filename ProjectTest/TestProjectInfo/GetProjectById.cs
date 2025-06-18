using Microsoft.Playwright;
using System.Net;

namespace ProjectTest.TestProjectInfo
{
    [TestFixture]
    public class GetProjectById
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _context;
        private string baseUrl = "https://localhost:7090";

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

        [Test]
        [TestCase("94d13f1f144c4bdaaac7ed290512ad37")]
        public async Task GetProjectWithValidValue(string Id)
        {
            // gửi yêu cầu GET với id
            var response = await _context.GetAsync($"/api/projectinfos/{Id}");
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        [TestCase("abcd1234")]
        public async Task GetProjectWithNonExistentId(string Id)
        {
            string requestUrl = $"/api/projectinfos/{Id}";
            TestContext.WriteLine($"Request URL being sent: {requestUrl}");
            // gửi yêu cầu GET với id
            var response = await _context.GetAsync(requestUrl);
            // 
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        [TestCase(" ")]
        public async Task GetProjectWithSpaceId(string Id)
        {
            // mã hóa Id đảm bảo playwright gửi nó như swagger ui
            string encodedId = Uri.EscapeDataString(Id);
            string requestUrl = $"/api/projectinfos/{encodedId}";
            TestContext.WriteLine(requestUrl);
            // gửi yêu cầu Get
            var response = await _context.GetAsync(requestUrl);
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
        }

    }
}
