using Microsoft.Playwright;
using ProjectTest.RequestModels;
using ProjectTest.ResponseModels;
using Shared.Helper;
using System.Net;
using System.Text.Json;

namespace ProjectTest.Test.DepartmentProjectTest
{
    public class UnassignDepartmentProjectTest
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _contextProject;
        private IAPIRequestContext _contextOrganization;
        private IAPIRequestContext _contextAuth;
        private string baseUrlAuth = "https://authorize-api-dev.lighttail.com";
        private string baseUrlProject = "https://localhost:7090";
        private string baseUrlDepartment = "https://organization-api-dev.lighttail.com";
        private string requestUrlProject = "/api/projectinfos";
        private string requestUrlOrganization = "/api/departments";
        private string token;

        [OneTimeSetUp]
        public async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _contextProject = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = baseUrlProject,
                IgnoreHTTPSErrors = true,

            });
            _contextOrganization = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = baseUrlDepartment,
                IgnoreHTTPSErrors = true,

            });
            _contextAuth = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = baseUrlAuth,
                IgnoreHTTPSErrors = true,

            });
            token = await Login();
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            if (_contextProject != null)
            {
                await _contextProject.DisposeAsync();
            }
            if (_contextOrganization != null)
            {
                await _contextOrganization.DisposeAsync();
            }
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }
        // login lấy token
        public async Task<string> Login()
        {
            LoginRequest requestBody = new LoginRequest()
            {
                Email = "philong@gmail.com",
                Password = "123456"
            };
            //chuyển đổi một đối tượng C# thành một chuỗi JSON 
            string jsonBody = JsonSerializer.Serialize(requestBody);
            //gửi yêu cầu POST
            var response = await _contextAuth.PostAsync("/api/auth/login", new APIRequestContextOptions
            {
                Data = jsonBody,
                Headers = new Dictionary<string, string>() { { "Content-Type", "application/json" } }
            });
            // assert
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
            string responseBody = await response.TextAsync();
            LoginResponse loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return loginResponse.Token;
        }
        private async Task<DepartmentResponse> CreateDepartment()
        {
            TestContext.WriteLine("Tạo Department để test");
            DepartmentRequest request = new()
            {
                Name = "test" + Guid.NewGuid().ToString(),
                CompanyId = "1fb6e17329f7445fbf9c8b9676627292",
                ManagerId = " ",
                Note = "test"
            };
            string jsonBody = JsonSerializer.Serialize(request);
            TestContext.WriteLine($"Request Body: {jsonBody}");
            var response = await _contextOrganization.PostAsync(requestUrlOrganization, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
                Data = jsonBody
            });
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));

            string responseBody = await response.TextAsync();
            ApiResponse<DepartmentResponse>? createResponse = JsonSerializer.Deserialize<ApiResponse<DepartmentResponse>>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return createResponse.Data;
        }

        private async Task<ProjectResponse> CreateProject()
        {
            TestContext.WriteLine("Tạo Project để test");
            ProjectRequest request = new()
            {
                Name = "test" + Guid.NewGuid().ToString().Substring(0, 8),
                DueDate = TimeHelper.GetUtcNow().AddDays(1),
                Description = "new project test",
                ExpireDate = TimeHelper.GetUtcNow().AddDays(30),
            };
            string jsonBody = JsonSerializer.Serialize(request);

            var response = await _contextProject.PostAsync(requestUrlProject, new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
                Data = jsonBody
            });
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));

            string responseBody = await response.TextAsync();
            ApiResponse<ProjectResponse>? createResponse = JsonSerializer.Deserialize<ApiResponse<ProjectResponse>>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return createResponse.Data;
        }
        private async Task DeleteProject(string id)
        {
            TestContext.WriteLine($"Đang cố gắng dọn dẹp: Xóa project với ID: {id}");
            var response = await _contextProject.DeleteAsync($"{requestUrlProject}/{id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
        }
        private async Task DeleteDepartment(string id)
        {
            TestContext.WriteLine($"Đang cố gắng dọn dẹp: Xóa department với ID: {id}");
            var response = await _contextOrganization.DeleteAsync($"{requestUrlOrganization}/{id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
        }

        [Test]
        public async Task UnassignDepartmentProject_ReturnSuccessfull()
        {
            // tạo project để test
            ProjectResponse project = await CreateProject();
            TestContext.WriteLine($"Id của project: {project.Id}");
            // tạo department để test
            DepartmentResponse department = await CreateDepartment();
            TestContext.WriteLine($"Id của department: {department.Id}");
            // gửi yêu cầu post
            var response = await _contextProject.PostAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            // Xác nhận kết quả
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
            // gửi yêu cầu Delete
            TestContext.WriteLine($"Đang thực hiện hủy gán");
            var unassignResponse = await _contextProject.DeleteAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi API hủy gán: {unassignResponse.Status}");
            TestContext.WriteLine($"Nội dung phản hồi API hủy gán: {await unassignResponse.TextAsync()}");

            // Xác nhận kết quả của hành động HỦY GÁN
            Assert.That((HttpStatusCode)unassignResponse.Status, Is.EqualTo(HttpStatusCode.NoContent));

            // Xóa Claim và Screen sau khi test
            await DeleteProject(project.Id);
            await DeleteDepartment(department.Id);
        }

        [Test]
        public async Task UnassignDepartmentProject_InvalidDepartmentId()
        {
            // tạo project để test
            ProjectResponse project = await CreateProject();
            TestContext.WriteLine($"Id của project: {project.Id}");
            // tạo department để test
            string departmentId = "nonexistdepartmentid";
            TestContext.WriteLine($"Id của department: {departmentId}");
            // gửi yêu cầu post
            var response = await _contextProject.DeleteAsync($"/api/departmentprojects/{departmentId}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            // Xác nhận kết quả
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            // dọn dẹp 
            DeleteProject(project.Id);
        }

        [Test]
        public async Task UnassignDepartmentProject_InvalidProjectId()
        {
            // tạo project để test
            string projectId = "nonexistprojectid";
            TestContext.WriteLine($"Id của project: {projectId}");
            // tạo department để test
            DepartmentResponse department = await CreateDepartment();
            TestContext.WriteLine($"Id của department: {department.Id}");
            // gửi yêu cầu post
            var response = await _contextProject.DeleteAsync($"/api/departmentprojects/{department.Id}/{projectId}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            // Xác nhận kết quả
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            // dọn dẹp 
            DeleteDepartment(department.Id);
        }
        [Test]
        public async Task UnassignDepartmentProject_AlreadyUnassigned()
        {
            // tạo project để test
            ProjectResponse project = await CreateProject();
            TestContext.WriteLine($"Id của project: {project.Id}");
            // tạo department để test
            DepartmentResponse department = await CreateDepartment();
            TestContext.WriteLine($"Id của department: {department.Id}");
            // gửi yêu cầu post
            var response = await _contextProject.PostAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi: {response.Status}");
            TestContext.WriteLine($"Nội dung phản hồi: {await response.TextAsync()}");

            // Xác nhận kết quả
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK));
            // gửi yêu cầu Delete
            TestContext.WriteLine($"Đang thực hiện hủy gán");
            var fristunassignResponse = await _contextProject.DeleteAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi API hủy gán: {fristunassignResponse.Status}");
            TestContext.WriteLine($"Nội dung phản hồi API hủy gán: {await fristunassignResponse.TextAsync()}");

            // Xác nhận kết quả của hành động HỦY GÁN
            Assert.That((HttpStatusCode)fristunassignResponse.Status, Is.EqualTo(HttpStatusCode.NoContent));
            // gửi yêu cầu hủy gán lần 2
            TestContext.WriteLine($"Đang thực hiện hủy gán lần 2");
            var secondunassignResponse = await _contextProject.DeleteAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
                {
                    { "Content-Type", "application/json" },
                    { "Authorization", $"Bearer {token}" }
                },
            });
            TestContext.WriteLine($"Trạng thái phản hồi API hủy gán: {secondunassignResponse.Status}");
            TestContext.WriteLine($"Nội dung phản hồi API hủy gán: {await secondunassignResponse.TextAsync()}");

            // Xác nhận kết quả của hành động HỦY GÁN
            Assert.That((HttpStatusCode)secondunassignResponse.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            // Xóa Claim và Screen sau khi test
            await DeleteProject(project.Id);
            await DeleteDepartment(department.Id);
        }
    }
}