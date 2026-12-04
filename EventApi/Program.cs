using System.Reflection;
using EventApi.Data;
using EventApi.DTOs.Responses;
using EventApi.Middleware;
using EventApi.Services;
using EventApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ===== Phase 2: REST API quản lý sự kiện =====
builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Trả JSON lỗi thống nhất (ApiErrorResponse) thay cho ProblemDetails mặc định của model binding.
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        var payload = new ApiErrorResponse(
            StatusCodes.Status400BadRequest,
            "Dữ liệu đầu vào không hợp lệ.")
        {
            Errors = errors,
            TraceId = context.HttpContext.TraceIdentifier
        };

        return new JsonResult(payload) { StatusCode = StatusCodes.Status400BadRequest };
    };
});

builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Swagger / OpenAPI: giữ nguyên built-in OpenAPI phía trên, bổ sung Swagger UI (Swashbuckle 10.1.7).
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EventApi - Hệ thống đăng ký sự kiện và check-in",
        Version = "v1",
        Description = "Phase 2: REST API quản lý sự kiện (tạo, liệt kê, xem chi tiết, cập nhật, xóa sự kiện). "
                      + "Nghiệp vụ đăng ký / hủy đăng ký / check-in thuộc các phase sau."
    });

    options.EnableAnnotations();

    // Mô tả Request/Response DTO và tham số được lấy từ XML comments trong source code.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// The base connection string lives in appsettings.json without a password.
// Supply the PostgreSQL password through the POSTGRES_PASSWORD environment
// variable, User Secrets (Development), or a complete
// ConnectionStrings__Default environment variable.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");

var postgresPassword = builder.Configuration["POSTGRES_PASSWORD"];
if (!string.IsNullOrWhiteSpace(postgresPassword))
{
    var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString)
    {
        Password = postgresPassword
    };
    connectionString = connectionStringBuilder.ConnectionString;
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Trang chủ của EventApi (http://localhost:5040/) tự chuyển tới Swagger UI.
        options.RoutePrefix = string.Empty;
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "EventApi v1 (Swagger)");
    });
}

app.UseHttpsRedirection();

// JSON lỗi thống nhất cho các route không tồn tại (404).
app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == StatusCodes.Status404NotFound
        && !context.Response.HasStarted
        && context.Response.ContentType is null)
    {
        await ApiErrorResponseWriter.WriteAsync(
            context,
            StatusCodes.Status404NotFound,
            "Không tìm thấy tài nguyên được yêu cầu.");
    }
});

app.MapControllers();

app.Run();
