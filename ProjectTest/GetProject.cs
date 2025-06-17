using Microsoft.Playwright;
using System.Net;

namespace ProjectTest
{
    [TestFixture]
    public class Tests
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _context;


        [OneTimeSetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _context = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = "https://localhost:7090", // Đảm bảo URL này khớp với API của bạn (HTTP/HTTPS)
                IgnoreHTTPSErrors = true, // Cần thiết nếu dùng HTTPS với chứng chỉ tự ký
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    { "Accept", "application/json" }
                    // Thêm Authorization header nếu API yêu cầu xác thực
                    // { "Authorization", "Bearer YOUR_ACCESS_TOKEN" }
                }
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
        public async Task GetProjectInfos_WithDefaultParameters_ReturnsSuccessAndData()
        {
            // Gửi yêu cầu GET không kèm query parameter để sử dụng giá trị mặc định của API
            var response = await _context.GetAsync("/api/projectinfos");

            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
        [Test]
        [TestCase(0,10)]
        public async Task GetProjectInfos_WithZeroPageIndex(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"/api/projectinfos?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.InternalServerError,(HttpStatusCode) response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        [TestCase(1,0)]
        public async Task GetProjectInfos_WithZeroPageSize(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"/api/projectinfos?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        [TestCase(-1,-1)]
        public async Task GetProjectInfos_WithNegativePageIndex(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"/api/projectinfos?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.InternalServerError, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }

        [Test]
        [TestCase(1,1)]
        public async Task GetProjectInfos_WithValidParameters_ReturnsSuccess(int pageindex, int pagesize)
        {
            // Gửi yêu cầu GET kèm theo query parameter
            var response = await _context.GetAsync($"/api/projectinfos?pageIndex={pageindex}&pageSize={pagesize}");
            // 3. Assert (Xác nhận kết quả)
            Assert.AreEqual(HttpStatusCode.OK, (HttpStatusCode)response.Status);

            TestContext.WriteLine($"Response Body: {await response.TextAsync()}");
        }
    }
}