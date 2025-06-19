using Microsoft.EntityFrameworkCore;
using Project.API.Middleware;
using Project.Application.Common;
using Project.Application.Features.DepartmentProjects.Commands.AssignDepartmentProject;
using Project.Application.Features.DepartmentProjects.Commands.UnassignDepartmentProject;
using Project.Application.Features.Projects.Commands.CreateProject;
using Project.Application.Features.Projects.Commands.DeleteProject;
using Project.Application.Features.Projects.Commands.UpdateProject;
using Project.Application.Features.Projects.Queries.GetByIdProject;
using Project.Application.Features.Projects.Queries.GetPagingProject;
using Project.Application.Features.ProjectTasks.Commands.CreateProjectTask;
using Project.Application.Features.ProjectTasks.Commands.DeleteProjectTask;
using Project.Application.Features.ProjectTasks.Commands.UpdateProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetPagingProjectTask;
using Project.Application.Features.ProjectTasks.Queries.GetProjectTaskById;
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
using Project.Infratructure.Persistence.Database;
using Project.Infratructure.Persistence.Repositories;
using Project.Infratructure.UOW;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Lấy DatabaseSettings từ configuration
DatabaseSettings dbSettings = builder.Configuration.GetSection("Database").Get<DatabaseSettings>()!;

dbSettings.Display();

// Lấy connection string từ method GetConnectionString
string connectionString = dbSettings?.GetConnectionString()
                       ?? "Host=localhost;Port=5432;Database=your_db;Username=your_user;Password=your_password";

// Đăng ký DbContext với PostgreSQL
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseNpgsql(connectionString));

// Đăng ký DatabaseSeeder
builder.Services.AddTransient<DatabaseSeeder>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Đăng ký các repository
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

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
builder.Services.AddScoped<IQueryHandler<GetProjectByIdQuery, ProjectInfo>, GetProjectByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPagingProjectQuery, PageResult<ProjectResponse>>, GetPagingProjectQueryHandler>();


builder.Services.AddScoped<IQueryHandler<GetProjectTaskByIdQuery, ProjectTask>, GetProjectTaskByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPagingProjectTaskQuery, PageResult<ProjectTaskResponse>>, GetPagingProjectTaskQueryHandler>();


builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7021/swagger/index.html");
});
//Đăng ký HttpClient
builder.Services.AddHttpClient<IAccountService, AccountService>(client =>
{
    client.BaseAddress = new Uri("https://authorize-api-dev.lighttail.com/swagger/index.html");
});
builder.Services.AddHttpClient<IUserInfoService, UserInfoService>(client =>
{
    client.BaseAddress = new Uri("https://authorize-api-dev.lighttail.com/swagger/index.html");
});

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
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

app.UseAuthorization();

app.MapControllers();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.Run();
