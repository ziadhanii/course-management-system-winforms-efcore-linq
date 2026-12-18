using System.ComponentModel.DataAnnotations;
using System.Text;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Auth;

internal static class AccountProvisioning
{
    public static async Task<int> RunAsync(IServiceProvider services, string[] args)
    {
        if (args[0] == "link-student")
            return await LinkStudentAsync(services, args);

        var validEmail = args.Length >= 3 && args[2].Length <= 254 && new EmailAddressAttribute().IsValid(args[2]);
        int? instructorId = args.Length == 4 && int.TryParse(args[3], out var id) && id > 0 ? id : null;
        var role = args.Length switch
        {
            3 when args[1] == Roles.Admin => Roles.Admin,
            4 when args[1] == Roles.Instructor && instructorId is not null => Roles.Instructor,
            _ => null
        };
        if (!validEmail || role is null || Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Use an interactive terminal: provision-user Admin <email> or provision-user Instructor <email> <instructorId>.");
            return 2;
        }

        await using var scope = services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        if (instructorId is int profileId && !await repository.Instructors.AnyAsync(x => x.Id == profileId))
        {
            Console.Error.WriteLine("Instructor profile not found.");
            return 2;
        }

        Console.Write("New password (hidden): ");
        var password = ReadPassword();
        var auth = scope.ServiceProvider.GetRequiredService<AuthService>();
        var (_, result) = await auth.CreateAsync(args[2], password, role, instructorId, CancellationToken.None);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                Console.Error.WriteLine(error.Description);
            return 1;
        }

        Console.WriteLine($"Created {role} account.");
        return 0;
    }

    private static async Task<int> LinkStudentAsync(IServiceProvider services, string[] args)
    {
        if (args.Length != 3 || !int.TryParse(args[2], out var id) || id <= 0)
        {
            Console.Error.WriteLine("Usage: link-student <verified-account-id> <studentId>.");
            return 2;
        }

        await using var scope = services.CreateAsyncScope();
        var students = scope.ServiceProvider.GetRequiredService<IUnitOfWork>().Students;
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await users.FindByIdAsync(args[1]);
        if (user is null || !await users.IsInRoleAsync(user, Roles.Student) || user.StudentId is not null
            || !await students.AnyAsync(x => x.Id == id) || await users.Users.AnyAsync(x => x.StudentId == id))
        {
            Console.Error.WriteLine("No unlinked Student account or available student profile matched those IDs.");
            return 1;
        }

        user.StudentId = id;
        if (!(await users.UpdateAsync(user)).Succeeded)
            return 1;

        Console.WriteLine("Student account linked.");
        return 0;
    }

    private static string ReadPassword()
    {
        var value = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return value.ToString();
            }
            if (key.Key == ConsoleKey.Backspace && value.Length > 0)
                value.Length--;
            else if (!char.IsControl(key.KeyChar))
                value.Append(key.KeyChar);
        }
    }
}
