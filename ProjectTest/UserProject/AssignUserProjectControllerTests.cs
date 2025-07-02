using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Project.API.Tests.UserProfile
{
    [TestFixture]
    public class AssignUserProjectControllerTests
    {
        private IPlaywright _playwright;
        private IAPIRequestContext _context;
        private const string baseUrl = "https://localhost:7090"; // Cập nhật cổng thành 7090
        private const string requestUrl = "/api/UserProject";
        private const string AuthToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjI1ODJlODBmYzBkZjRhMTg4MWI3OTRkYWIzNmQ5NDlkIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiQWRtaW4iLCJleHAiOjE3NTEyODYwNTIsImlzcyI6Ik5oYU1heU1heSIsImF1ZCI6Ik5oYU1heU1heSJ9.9cemMg-5qd0tV_xg9MyiIpwMlKXaXkI-EL8ReqzdAng";
        private const string ValidUserId = "96e981d673804233b8143c99be805b31";
        private const string ValidProjectId = "138db8c9fa67420a899ff7c65eeee000";
        private const string InvalidProjectId = "nonexistent-proj";
        private const string InvalidUserId = "nonexistent-user";

        [OneTimeSetUp]
        public async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _context = await _playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = baseUrl,
                IgnoreHTTPSErrors = true,
                Timeout = 60000
            });
        }

        [OneTimeTearDown]
        public async Task TearDown()
        {
            if (_context != null)
            {
                await _context.DisposeAsync();
            }
            _playwright?.Dispose();
        }

        [Test]
        public async Task AssignUserProject_WithValidIds_ReturnsOk()
        {
            // Arrange
            var assignUrl = $"{requestUrl}/{ValidProjectId}/{ValidUserId}";
            var requestOptions = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" },
                { "Authorization", $"Bearer {AuthToken}" }
            };

            // Act
            var response = await _context.PostAsync(assignUrl, new APIRequestContextOptions { Headers = requestOptions });

            // Assert
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.OK), "Expected HTTP 200 OK");
            var responseBody = await response.TextAsync();
            TestContext.Out.WriteLine($"Response body: {responseBody}");
            Assert.That(responseBody, Does.Contain("SuccessCreate"), "Expected response to contain success message");
        }

        [Test]
        public async Task AssignUserProject_WithInvalidProjectId_ReturnsBadRequest()
        {
            // Arrange
            var assignUrl = $"{requestUrl}/{InvalidProjectId}/{ValidUserId}";
            var requestOptions = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" },
                { "Authorization", $"Bearer {AuthToken}" }
            };

            // Act
            var response = await _context.PostAsync(assignUrl, new APIRequestContextOptions { Headers = requestOptions });

            // Assert
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest), "Expected HTTP 400 Bad Request");
            var responseBody = await response.TextAsync();
            TestContext.Out.WriteLine($"Response body: {responseBody}");
            Assert.That(responseBody, Does.Contain("Project Info: NotFound"), "Expected response to contain project not found message");
        }

        [Test]
        public async Task AssignUserProject_WithInvalidUserId_ReturnsBadRequest()
        {
            // Arrange
            var assignUrl = $"{requestUrl}/{ValidProjectId}/{InvalidUserId}";
            var requestOptions = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" },
                { "Authorization", $"Bearer {AuthToken}" }
            };

            // Act
            var response = await _context.PostAsync(assignUrl, new APIRequestContextOptions { Headers = requestOptions });

            // Assert
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest), "Expected HTTP 400 Bad Request");
            var responseBody = await response.TextAsync();
            TestContext.Out.WriteLine($"Response body: {responseBody}");
            Assert.That(responseBody, Does.Contain("User Info: NotFound"), "Expected response to contain user not found message");
        }

        [Test]
        public async Task AssignUserProject_WithDuplicate_ReturnsBadRequest()
        {
            // Arrange
            var assignUrl = $"{requestUrl}/{ValidProjectId}/{ValidUserId}";
            var requestOptions = new Dictionary<string, string>
            {
                { "Content-Type", "application/json" },
                { "Authorization", $"Bearer {AuthToken}" }
            };

            // Act
            var response = await _context.PostAsync(assignUrl, new APIRequestContextOptions { Headers = requestOptions });

            // Assert
            Assert.That((HttpStatusCode)response.Status, Is.EqualTo(HttpStatusCode.BadRequest), "Expected HTTP 400 Bad Request");
            var responseBody = await response.TextAsync();
            TestContext.Out.WriteLine($"Response body: {responseBody}");
            Assert.That(responseBody, Does.Contain("DuplicateRecord"), "Expected response to contain duplicate record message");
        }
    }
}