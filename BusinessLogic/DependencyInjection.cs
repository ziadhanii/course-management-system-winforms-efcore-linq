using BusinessLogic.Interfaces;
using BusinessLogic.Mappings;
using BusinessLogic.Services;
using BusinessLogic.Validators;
using DataAccess.Context;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogic;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, string connectionString)
    {
        // register DbContext
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        // register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // register mapster
        services.AddMapsterConfiguration();

        // register FluentValidation
        services.AddValidatorsFromAssemblyContaining<StudentCreateValidator>();

        // register services
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IInstructorService, InstructorService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ICourseSessionService, CourseSessionService>();

        return services;
    }
}
