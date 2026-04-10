using BusinessLogic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Presentation.Forms;

namespace Presentation;

internal static class Program
{
    private static IServiceProvider ServiceProvider { get; set; } = null!;

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var host = CreateHostBuilder().Build();
        ServiceProvider = host.Services;

        Application.Run(ServiceProvider.GetRequiredService<MainForm>());
    }

    static IHostBuilder CreateHostBuilder()
    {
        return Host.CreateDefaultBuilder()
            .ConfigureServices((services) =>
            {
                // Configure connection string - update this for your environment
                const string connectionString =
                    "Server=.;Database=Course-Management-DB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

                // Add application services (repositories, services, DbContext)
                services.AddApplicationServices(connectionString);

                // Register Forms
                services.AddTransient<MainForm>();

                // Student Forms
                services.AddTransient<StudentListForm>();
                services.AddTransient<StudentEditForm>();
                services.AddTransient<StudentDetailsForm>();

                // Department Forms
                services.AddTransient<DepartmentListForm>();
                services.AddTransient<DepartmentEditForm>();

                // Instructor Forms
                services.AddTransient<InstructorListForm>();
                services.AddTransient<InstructorEditForm>();

                // Course Forms
                services.AddTransient<CourseListForm>();
                services.AddTransient<CourseEditForm>();

                // Course Session Forms
                services.AddTransient<CourseSessionListForm>();
                services.AddTransient<CourseSessionEditForm>();
                services.AddTransient<AttendanceForm>();
            });
    }
}