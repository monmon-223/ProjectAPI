using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTest.ProjectTask
{
     public class GetProjectTaskById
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
        [TestCase("50906a9d58ce41dba8a486ca872de2a0")]
        public async Task GetProjectTaskWithValidValue(string Id)
        {
            // gửi yêu cầu GET với id
            var response = await _context.GetAsync($"{requestUrl}/{Id}");
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase("abcd1234")]
        public async Task GetProjectTaskWithNonExistentId(string Id)
        {
            TestContext.WriteLine($"Request URL being sent: {requestUrl}/{Id}");
            // gửi yêu cầu GET với id
            var response = await _context.GetAsync($"{requestUrl}/{Id}");
            // 
            Assert.AreEqual(HttpStatusCode.InternalServerError, (HttpStatusCode)response.Status);
            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase(" ")]
        public async Task GetProjectTaskWithSpaceId(string Id)
        {
            // mã hóa Id đảm bảo playwright gửi nó như swagger ui
            string encodedId = Uri.EscapeDataString(Id);
            TestContext.WriteLine(requestUrl);
            // gửi yêu cầu Get
            var response = await _context.GetAsync($"{requestUrl}/{encodedId}");
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)response.Status);
        }
    }
}
