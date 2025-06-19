using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTest.ProjectTask
{
    [TestFixture]
    public class GetProjectTask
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
        [Test]
        public async Task GetProjectTask_WithDefaultParameters()
        {
            // Gửi yêu cầu GET không kèm query parameter để sử dụng giá trị mặc định của API
            var response = await _context.GetAsync(requestUrl);

            //  Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase(0, 10)]
        public async Task GetProjectTask_WithZeroPageIndex(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"{requestUrl}?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.InternalServerError, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase(1, 0)]
        public async Task GetProjectTask_WithZeroPageSize(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"{requestUrl}?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase(-1, -1)]
        public async Task GetProjectTask_WithNegative(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"{requestUrl}?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.InternalServerError, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase(1, 1)]
        public async Task GetProjectTask_WithValidParameters(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"{requestUrl}?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
    }
}
