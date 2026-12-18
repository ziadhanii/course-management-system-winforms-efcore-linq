using API.Auth;
using API.Infrastructure;
using BusinessLogic;
using Microsoft.OpenApi;

var provisioning = args.FirstOrDefault() is "provision-user" or "link-student";
var builder = WebApplication.CreateBuilder(provisioning ? [] : args);

var connectionString = builder.Configuration.GetConnectionString("CourseManagement")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:CourseManagement before starting the API.");

builder.Services.AddApplicationServices(connectionString);
builder.Services.AddCourseAuthentication(builder.Configuration, connectionString);
builder.Services.AddScoped<PagedQueries>();
builder.Services.AddScoped<ResourceRestoreService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Course Management API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the access token from POST /api/auth/login."
    });
    options.OperationFilter<BearerOperationFilter>();
});

var app = builder.Build();
if (provisioning)
{
    Environment.ExitCode = await AccountProvisioning.RunAsync(app.Services, args);
    return;
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program;
