using Microsoft.EntityFrameworkCore;
using Project.API.Middleware;
using Project.Application.Interfaces.CQRS;
using Project.Application.Interfaces.Repositories;
using Project.Application.Interfaces.UnitOfWork;
using Project.Application.UseCases;
using Project.Infrastructure.Persistence.Configurations;
using Project.Infrastructure.Persistence.Database;
using Project.Infratructure.Persistence.Database;
using Project.Infratructure.Persistence.Repositories;
using Project.Infratructure.UOW;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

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
builder.Services.AddSwaggerGen();

// Đăng ký các repository
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Đăng ký các dịch vụ cần thiết
builder.Services.AddScoped<IUseCaseDispatcher, UseCaseDispatcher>();

// Đăng ký các command handler


// Đăng ký các query handler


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
