using API.Infrastructure;
using BusinessLogic;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CourseManagement")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:CourseManagement before starting the API.");

builder.Services.AddApplicationServices(connectionString);
builder.Services.AddScoped<PagedQueries>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Course Management API",
    Version = "v1"
}));

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();

public partial class Program;
