using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using ProjectTest.RequestModels;
using ProjectTest.ResponseModels;
using Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ProjectTest.Test.DepartmentProjectTest
{
    public class AssignDepartmentProjectTest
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
        public async Task AssignDepartmentProject_ReturnSuccessfull()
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
            // dọn dẹp 
            DeleteProject(project.Id);
            DeleteDepartment(department.Id);
        }

        [Test]
        public async Task AssignDepartmentProject_InvalidDepartmentId()
        {
            // tạo project để test
            ProjectResponse project = await CreateProject();
            TestContext.WriteLine($"Id của project: {project.Id}");
            // tạo department để test
            string departmentId = "nonexistdepartmentid";
            TestContext.WriteLine($"Id của department: {departmentId}");
            // chuẩn bị data
            DepartmentProjectRequest request = new()
            {
                DepartmentId = departmentId,
                ProjectId = project.Id,
            };
            // chuyển đổi thành json
            string jsonBody = JsonSerializer.Serialize(request);
            // gửi yêu cầu post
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

            // Xác nhận kết quả
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            // dọn dẹp 
            DeleteProject(project.Id);
        }

        [Test]
        public async Task AssignDepartmentProject_InvalidProjectId()
        {
            // tạo project để test
            string projectId = "nonexistprojectid";
            TestContext.WriteLine($"Id của project: {projectId}");
            // tạo department để test
            DepartmentResponse department = await CreateDepartment();
            TestContext.WriteLine($"Id của department: {department.Id}");
            // chuẩn bị data
            DepartmentProjectRequest request = new()
            {
                DepartmentId = department.Id,
                ProjectId = projectId,
            };
            // chuyển đổi thành json
            string jsonBody = JsonSerializer.Serialize(request);
            // gửi yêu cầu post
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

            // Xác nhận kết quả
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest));
            // dọn dẹp 
            DeleteDepartment(department.Id);
        }

        [Test]
        public async Task AssignScreenClaim_AlreadyAssigned()
        {
            // tạo project để test
            ProjectResponse project = await CreateProject();
            TestContext.WriteLine($"Id của project: {project.Id}");
            // tạo department để test
            DepartmentResponse department = await CreateDepartment();
            TestContext.WriteLine($"Id của department: {department.Id}");

            // gửi yêu cầu post lần đầu (mong đợi thành công)
            var firstResponse = await _contextProject.PostAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
        {
            // { "Content-Type", "application/json" }, // Bỏ dòng này nếu API không yêu cầu request body. Giữ lại nếu nó không gây lỗi.
            { "Authorization", $"Bearer {token}" }
        },
                // KHÔNG CÓ Data = jsonBody Ở ĐÂY (quan trọng, bạn đã làm đúng bước này)
            });
            TestContext.WriteLine($"Trạng thái phản hồi lần đầu: {firstResponse.Status}");
            TestContext.WriteLine($"Nội dung phản hồi lần đầu: {await firstResponse.TextAsync()}");

            // Xác nhận kết quả lần đầu: phải là OK
            Assert.That((HttpStatusCode)firstResponse.Status, Is.EqualTo(HttpStatusCode.OK), "Yêu cầu gán lần đầu tiên phải thành công (OK).");

            // gửi yêu cầu post lần hai (mong đợi BadRequest vì đã được gán)
            var secondResponse = await _contextProject.PostAsync($"/api/departmentprojects/{department.Id}/{project.Id}", new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>()
        {
            // { "Content-Type", "application/json" }, // Bỏ dòng này nếu API không yêu cầu request body.
            { "Authorization", $"Bearer {token}" }
        },
                // KHÔNG CÓ Data = jsonBody Ở ĐÂY
            });

            // SỬA CÁC DÒNG NÀY ĐỂ DÙNG secondResponse!
            TestContext.WriteLine($"Trạng thái phản hồi lần hai: {secondResponse.Status}");
            TestContext.WriteLine($"Nội dung phản hồi lần hai: {await secondResponse.TextAsync()}");

            // Xác nhận kết quả lần hai: phải là BadRequest
            Assert.That((HttpStatusCode)secondResponse.Status, Is.EqualTo(HttpStatusCode.BadRequest), "Yêu cầu gán lần hai (trùng lặp) phải trả về BadRequest.");

            // dọn dẹp
            DeleteProject(project.Id);
            DeleteDepartment(department.Id);
        }
    }
}
