using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using Project.API.Middleware;
using Project.Application.Common;
using Project.Application.Features.DepartmentProjects.Commands.AssignDepartmentProject;
using Project.Application.Features.DepartmentProjects.Commands.UnassignDepartmentProject;
using Project.Application.Features.DepartmentProjects.Queries.IsInCompanyDepartment;
using Project.Application.Features.DepartmentProjects.Queries.IsInCompanyTask;
using Project.Application.Features.ProjectByDepartment.Queries;
using Project.Application.Features.Projects.Commands.CreateProject;
using Project.Application.Features.Projects.Commands.DeleteProject;
using Project.Application.Features.Projects.Commands.UpdateProject;
using Project.Application.Features.Projects.Queries.GetByIdProject;
using Project.Application.Features.Projects.Queries.GetPagingOwnerProject;
using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Features.Projects.Queries.GetPagingProjectsByUserId;
using Project.Application.Features.Projects.Queries.GetProjectByUser;
using Project.Application.Features.ProjectTasks.Commands.CreateProjectTask;
using Project.Application.Features.ProjectTasks.Commands.DeleteProjectTask;
using Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetProjectTaskById;
using Project.Application.Features.ProjectTasks.Queries.GetProjectTasksByUserId;
using Project.Application.Features.ProjectTasks.Queries.GetTasksByProjectId;
using Project.Application.Features.ProjectTasks.Queries.UpdateProjectTask;
using Project.Application.Features.ProjectTaskss.Commands.DeleteProjectTask;
using Project.Application.Features.UserProjects.Commands.AssignUserProject;
using Project.Application.Features.UserProjects.Commands.UnassignUserProject;
using Project.Application.Interfaces.CQRS;
using Project.Application.Interfaces.CQRS.Commands;
using Project.Application.Interfaces.CQRS.Queries;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.UnitOfWork;
using Project.Application.UseCases;
using Project.Domain.Entities;
using Project.Infrastructure.Dependencies;
using Project.Infrastructure.Persistence.Configurations;
using Project.Infrastructure.Persistence.Database;
using Project.Infrastructure.Services;
using Project.Infratructure.Persistence.Database;
using Project.Infratructure.Persistence.Repositories;
using Project.Infratructure.UOW;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddHttpContextAccessor();

// Lấy DatabaseSettings từ configuration
DatabaseSettings dbSettings = builder.Configuration.GetSection("Database").Get<DatabaseSettings>()!;

dbSettings.Display();

// Lấy connection string từ method GetConnectionString
string connectionString = dbSettings?.GetConnectionString()
                       ?? "Host=localhost;Port=5432;Database=your_db;Username=your_user;Password=your_password";

// Đăng ký DbContext với PostgreSQL
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorCodesToAdd: null);
    }));

// Đăng ký DatabaseSeeder
builder.Services.AddTransient<DatabaseSeeder>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
    //ADD JWT BEARER SECURITY DEFINITION
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Nhập token theo định dạng: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        //Type = SecuritySchemeType.ApiKey,
        Type = SecuritySchemeType.Http,//ko cần thêm token phía trước
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                In = ParameterLocation.Header,
                Name = "Bearer",
                Scheme = "Bearer"
            },
            new List<string>()
        }
    });
});

// Đăng ký các repository
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings")
);

// Đăng ký các dịch vụ cần thiết
builder.Services.AddScoped<IUseCaseDispatcher, UseCaseDispatcher>();

// Đăng ký các command handler
builder.Services.AddScoped<ICommandHandler<CreateProjectCommand, ProjectInfo>, CreateProjectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProjectCommand, ProjectInfo>, UpdateProjectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteProjectCommand>, DeleteProjectCommandHandler>();

builder.Services.AddScoped<ICommandHandler<CreateProjectTaskCommand, ProjectTask>, CreateProjectTaskCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProjectTaskCommand, ProjectTask>, UpdateProjectTaskCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteProjectTaskCommand>, DeleteProjectTaskCommandHandler>();
builder.Services.AddScoped<ICommandHandler<AssignDepartmentProjectCommand, DepartmentProject>, AssignDepartmentProjectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UnassignDepartmentProjectCommand>, UnassignDepartmentProjectCommandHandler>();

builder.Services.AddScoped<ICommandHandler<AssignUserProjectCommand, UserProject>, AssignUserProjectCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UnassignUserProjectCommand>, UnassignUserProjectCommandHandler>();

// Đăng ký các query handler
builder.Services.AddScoped<IQueryHandler<GetProjectByIdQuery, ProjectByIdResponse>, GetProjectByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPagingOwnerProjectQuery, PageResult<ProjectOwnerResponse>>, GetPagingOwnerProjectQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPagingProjectQuery, PageResult<ProjectResponse>>, GetPagingProjectQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetProjectByDepartmentQuery, List<ProjectByDepartmentResponse>>, GetProjectByDepartmentQueryHandler>();
builder.Services.AddScoped<IQueryHandler<IsInCompanyQuery, bool>, IsInCompanyQueryHandler>();
builder.Services.AddScoped<IQueryHandler<IsInCompanyTaskQuery, bool>, IsInCompanyTaskQueryHandler>();

builder.Services.AddScoped<IQueryHandler<GetProjectByUserQuery, PageResult<ProjectOwnerResponse>>, GetProjectByUserQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetTasksByProjectIdQuery, PageResult<ProjectTaskResponse>>, GetTasksByProjectIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetProjectTaskByIdQuery, ProjectTask>, GetProjectTaskByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPagingProjectTaskQuery, PageResult<ProjectTaskResponse>>, GetPagingProjectTaskQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPagingProjectTasksByUserIdQuery, PageResult<ProjectTaskResponse>>, GetPagingProjectTasksByUserIdQueryHandler>();
//Đăng ký lấy thông tin từ token
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

//Đăng ký HttpClient
builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(client =>
{
    client.BaseAddress = new Uri("https://organization-api-dev.lighttail.com/swagger/index.html");
}).AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2)));

builder.Services.AddHttpClient<IAccountService, AccountService>(client =>
{
    client.BaseAddress = new Uri("https://authorize-api-dev.lighttail.com/swagger/index.html");
}).AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2)));

builder.Services.AddHttpClient<IUserInfoService, UserInfoService>(client =>
{
    client.BaseAddress = new Uri("https://authorize-api-dev.lighttail.com/swagger/index.html");
}).AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2)));

builder.Services.AddHttpClient<IClaimService, ClaimService>(client =>
{
    client.BaseAddress = new Uri("https://authorize-api-dev.lighttail.com/swagger/index.html");
}).AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2)));

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwtSettings!.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        RoleClaimType = ClaimTypes.Role
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    statusCode = 401,
                    message = "Unauthorized – Token missing or invalid.",
                    timestamp = DateTime.UtcNow
                }));
            }
        },
        OnForbidden = async context =>
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    statusCode = 403,
                    message = "Forbidden – You don't have permission.",
                    timestamp = DateTime.UtcNow
                }));
            }
        }
    };
});

var app = builder.Build();

// Gọi Seed() khi khởi động
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    seeder.Seed();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.Run();
