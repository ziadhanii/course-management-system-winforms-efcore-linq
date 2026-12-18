using System.Security.Claims;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Auth;

public sealed class ProfileService(UserManager<AppUser> users, IUnitOfWork unitOfWork, CourseAccess access)
{
    public Task<AppUser?> GetCurrentUserAsync(ClaimsPrincipal principal) => users.GetUserAsync(principal);

    public async Task<ProfileResponse?> GetByIdAsync(string id)
    {
        var user = await users.FindByIdAsync(id);
        return user is null ? null : await ReadAsync(user, includeContact: true);
    }

    public async Task<ProfileResponse?> GetByStudentAsync(int studentId, CancellationToken cancellationToken)
    {
        if (!access.IsAdmin && (access.InstructorId is not int instructorId ||
            !await unitOfWork.CourseStudents.AnyAsync(x => x.StudentId == studentId && x.Course.InstructorId == instructorId)))
            return null;

        if (!await unitOfWork.Students.AnyAsync(x => x.Id == studentId))
            return null;
        var user = await users.Users.SingleOrDefaultAsync(x => x.StudentId == studentId, cancellationToken);
        return user is null ? null : await ReadAsync(user, includeContact: access.IsAdmin);
    }

    public async Task<ProfileResponse> ReadAsync(AppUser user, bool includeContact)
    {
        var student = user.StudentId is int studentId ? await unitOfWork.Students.GetByIdAsync(studentId) : null;
        var instructor = user.InstructorId is int instructorId ? await unitOfWork.Instructors.GetByIdAsync(instructorId) : null;
        var account = new ProfileAccount(user.Id, user.FirstName, user.LastName, includeContact ? user.Email : null,
            includeContact ? user.ContactEmail : null, includeContact ? user.PhoneNumber : null,
            (await users.GetRolesAsync(user)).ToArray());
        return new ProfileResponse(account,
            student is null ? null : new LinkedProfile(student.Id, student.FirstName, student.LastName, includeContact ? student.Phone : null),
            instructor is null ? null : new LinkedProfile(instructor.Id, instructor.FirstName, instructor.LastName, includeContact ? instructor.Phone : null));
    }

    public Task<IdentityResult> UpdateAsync(AppUser user, ProfileRequest request)
    {
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.ContactEmail = request.ContactEmail?.Trim();
        user.PhoneNumber = request.Phone?.Trim();
        return users.UpdateAsync(user);
    }

    public Task<IdentityResult> ChangePasswordAsync(AppUser user, ChangePasswordRequest request) =>
        users.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
}
