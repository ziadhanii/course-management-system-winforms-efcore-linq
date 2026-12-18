using BusinessLogic.DTOs;
using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;

namespace BusinessLogic.Services;

public class CourseSessionService(
    IUnitOfWork unitOfWork) : ICourseSessionService
{
    public async Task<Result<List<CourseSessionDto>>> GetAllSessionsAsync()
    {
        try
        {
            var sessions = await unitOfWork.CourseSessions.GetAllWithDetailsAsync();

            var dtos = sessions.Select(s => new CourseSessionDto
            {
                Id = s.Id,
                CourseId = s.CourseId,
                CourseName = s.Course.Name,
                InstructorId = s.InstructorId,
                InstructorName = $"{s.Instructor.FirstName} {s.Instructor.LastName}",
                Date = s.Date,
                Title = s.Title,
                AttendanceCount = s.CourseSessionAttendances.Count
            }).ToList();

            return Result<List<CourseSessionDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<CourseSessionDto>>.FailureResult($"Error retrieving sessions: {ex.Message}");
        }
    }

    public async Task<Result<List<CourseSessionDto>>> GetSessionsByCourseAsync(int courseId)
    {
        try
        {
            var sessions = await unitOfWork.CourseSessions.GetSessionsByCourseAsync(courseId);

            var dtos = sessions.Select(s => new CourseSessionDto
            {
                Id = s.Id,
                CourseId = s.CourseId,
                CourseName = s.Course.Name,
                InstructorId = s.InstructorId,
                InstructorName = $"{s.Instructor.FirstName} {s.Instructor.LastName}",
                Date = s.Date,
                Title = s.Title,
                AttendanceCount = s.CourseSessionAttendances.Count
            }).ToList();

            return Result<List<CourseSessionDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<CourseSessionDto>>.FailureResult($"Error retrieving sessions: {ex.Message}");
        }
    }

    public async Task<Result<CourseSessionDto>> GetSessionByIdAsync(int id)
    {
        try
        {
            var session = await unitOfWork.CourseSessions.GetSessionWithDetailsAsync(id);

            if (session == null)
                return Result<CourseSessionDto>.FailureResult("Session not found");

            var dto = new CourseSessionDto
            {
                Id = session.Id,
                CourseId = session.CourseId,
                CourseName = session.Course.Name,
                InstructorId = session.InstructorId,
                InstructorName = $"{session.Instructor.FirstName} {session.Instructor.LastName}",
                Date = session.Date,
                Title = session.Title,
                AttendanceCount = session.CourseSessionAttendances.Count
            };

            return Result<CourseSessionDto>.SuccessResult(dto);
        }
        catch (Exception ex)
        {
            return Result<CourseSessionDto>.FailureResult($"Error retrieving session: {ex.Message}");
        }
    }

    public async Task<Result<CourseSessionDto>> CreateSessionAsync(CourseSessionCreateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<CourseSessionDto>.ValidationFailure(["Session title is required"]);

            var courseExists = await unitOfWork.Courses.AnyAsync(c => c.Id == dto.CourseId);
            if (!courseExists)
                return Result<CourseSessionDto>.ValidationFailure(["Selected course does not exist"]);

            var instructorExists = await unitOfWork.Instructors.AnyAsync(i => i.Id == dto.InstructorId);
            if (!instructorExists)
                return Result<CourseSessionDto>.ValidationFailure(["Selected instructor does not exist"]);

            var session = new CourseSession
            {
                CourseId = dto.CourseId,
                InstructorId = dto.InstructorId,
                Date = dto.Date,
                Title = dto.Title
            };

            await unitOfWork.CourseSessions.AddAsync(session);
            await unitOfWork.SaveChangesAsync();

            return await GetSessionByIdAsync(session.Id);
        }
        catch (Exception ex)
        {
            return Result<CourseSessionDto>.FailureResult($"Error creating session: {ex.Message}");
        }
    }

    public async Task<Result<CourseSessionDto>> UpdateSessionAsync(CourseSessionUpdateDto dto)
    {
        try
        {
            var session = await unitOfWork.CourseSessions.GetByIdAsync(dto.Id);
            if (session == null)
                return Result<CourseSessionDto>.FailureResult("Session not found");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<CourseSessionDto>.ValidationFailure(["Session title is required"]);

            var courseExists = await unitOfWork.Courses.AnyAsync(c => c.Id == dto.CourseId);
            if (!courseExists)
                return Result<CourseSessionDto>.ValidationFailure(["Selected course does not exist"]);

            var instructorExists = await unitOfWork.Instructors.AnyAsync(i => i.Id == dto.InstructorId);
            if (!instructorExists)
                return Result<CourseSessionDto>.ValidationFailure(["Selected instructor does not exist"]);

            if (session.CourseId != dto.CourseId &&
                await unitOfWork.CourseSessionAttendances.AnyAsync(x => x.CourseSessionId == session.Id))
                return Result<CourseSessionDto>.FailureResult("Cannot move a session with attendance records");

            session.CourseId = dto.CourseId;
            session.InstructorId = dto.InstructorId;
            session.Date = dto.Date;
            session.Title = dto.Title;

            unitOfWork.CourseSessions.Update(session);
            await unitOfWork.SaveChangesAsync();

            return await GetSessionByIdAsync(session.Id);
        }
        catch (Exception ex)
        {
            return Result<CourseSessionDto>.FailureResult($"Error updating session: {ex.Message}");
        }
    }

    public async Task<Result> DeleteSessionAsync(int id)
    {
        try
        {
            var session = await unitOfWork.CourseSessions.GetByIdAsync(id);
            if (session == null)
                return Result.FailureResult("Session not found");

            var hasAttendance = await unitOfWork.CourseSessionAttendances.AnyAsync(a => a.CourseSessionId == id);
            if (hasAttendance)
                return Result.FailureResult("Cannot delete session with attendance records");

            unitOfWork.CourseSessions.Remove(session);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error deleting session: {ex.Message}");
        }
    }

    public async Task<Result<List<AttendanceDto>>> GetSessionAttendanceAsync(int sessionId)
    {
        try
        {
            var attendances = await unitOfWork.CourseSessionAttendances.GetAttendanceBySessionAsync(sessionId);

            var dtos = attendances.Select(a => new AttendanceDto
            {
                Id = a.Id,
                CourseSessionId = a.CourseSessionId,
                SessionTitle = a.CourseSession.Title,
                StudentId = a.StudentId,
                StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
                Grade = a.Grade,
                Notes = a.Notes
            }).ToList();

            return Result<List<AttendanceDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<AttendanceDto>>.FailureResult($"Error retrieving attendance: {ex.Message}");
        }
    }

    public async Task<Result<AttendanceDto>> AddAttendanceAsync(AttendanceCreateDto dto)
    {
        try
        {
            var sessionExists = await unitOfWork.CourseSessions.AnyAsync(s => s.Id == dto.CourseSessionId);
            if (!sessionExists)
                return Result<AttendanceDto>.ValidationFailure(["Selected session does not exist"]);

            var studentExists = await unitOfWork.Students.AnyAsync(s => s.Id == dto.StudentId);
            if (!studentExists)
                return Result<AttendanceDto>.ValidationFailure(["Selected student does not exist"]);

            var enrolled = await unitOfWork.CourseSessions.AnyAsync(s => s.Id == dto.CourseSessionId &&
                s.Course.CourseStudents.Any(x => x.StudentId == dto.StudentId));
            if (!enrolled)
                return Result<AttendanceDto>.ValidationFailure(["This student is not enrolled in the session's course"]);

            var alreadyExists = await unitOfWork.CourseSessionAttendances
                .AnyAsync(a => a.CourseSessionId == dto.CourseSessionId && a.StudentId == dto.StudentId);
            if (alreadyExists)
                return Result<AttendanceDto>.ValidationFailure(["Attendance record already exists for this student"]);

            var attendance = new CourseSessionAttendance
            {
                CourseSessionId = dto.CourseSessionId,
                StudentId = dto.StudentId,
                Grade = dto.Grade,
                Notes = dto.Notes
            };

            await unitOfWork.CourseSessionAttendances.AddAsync(attendance);
            await unitOfWork.SaveChangesAsync();

            var created = await unitOfWork.CourseSessionAttendances.GetAttendanceWithDetailsAsync(attendance.Id);

            return Result<AttendanceDto>.SuccessResult(new AttendanceDto
            {
                Id = created!.Id,
                CourseSessionId = created.CourseSessionId,
                SessionTitle = created.CourseSession.Title,
                StudentId = created.StudentId,
                StudentName = $"{created.Student.FirstName} {created.Student.LastName}",
                Grade = created.Grade,
                Notes = created.Notes
            });
        }
        catch (Exception ex)
        {
            return Result<AttendanceDto>.FailureResult($"Error adding attendance: {ex.Message}");
        }
    }

    public async Task<Result<AttendanceDto>> UpdateAttendanceAsync(AttendanceUpdateDto dto)
    {
        try
        {
            var attendance = await unitOfWork.CourseSessionAttendances.GetAttendanceWithDetailsAsync(dto.Id);

            if (attendance == null)
                return Result<AttendanceDto>.FailureResult("Attendance record not found");

            attendance.Grade = dto.Grade;
            attendance.Notes = dto.Notes;

            unitOfWork.CourseSessionAttendances.Update(attendance);
            await unitOfWork.SaveChangesAsync();

            return Result<AttendanceDto>.SuccessResult(new AttendanceDto
            {
                Id = attendance.Id,
                CourseSessionId = attendance.CourseSessionId,
                SessionTitle = attendance.CourseSession.Title,
                StudentId = attendance.StudentId,
                StudentName = $"{attendance.Student.FirstName} {attendance.Student.LastName}",
                Grade = attendance.Grade,
                Notes = attendance.Notes
            });
        }
        catch (Exception ex)
        {
            return Result<AttendanceDto>.FailureResult($"Error updating attendance: {ex.Message}");
        }
    }

    public async Task<Result> DeleteAttendanceAsync(int id)
    {
        try
        {
            var attendance = await unitOfWork.CourseSessionAttendances.GetByIdAsync(id);
            if (attendance == null)
                return Result.FailureResult("Attendance record not found");

            unitOfWork.CourseSessionAttendances.Remove(attendance);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error deleting attendance: {ex.Message}");
        }
    }
}
