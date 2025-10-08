using Grpc.Core;
using GrpcServiceProject;
using GrpcServiceProject.Shared;
using GrpcServiceProject.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace GrpcServiceProject.Services;

public class StudentService(ILogger<StudentService> logger, AppDbContext dbContext) : GrpcServiceProject.StudentService.StudentServiceBase
{
    private readonly ILogger<StudentService> _logger = logger;

    public override async Task<StudentResponse> CreateStudent(CreateStudentRequest request, ServerCallContext context)
    {
        var student = new Student
        {
            Course = request.Course,
            Faculty = request.Faculty,
            FullName = request.FullName,
            Group = request.Group,
            Specialty = request.Specialty,
        };

        await dbContext.AddAsync(student);
        await dbContext.SaveChangesAsync();
        
        return new StudentResponse
        {
            Id = student.Id,
            Course = student.Course,
            Faculty = student.Faculty,
            FullName = student.FullName,
            Group = student.Group,
            Specialty = student.Specialty
        };
    }

    public override async Task<StudentResponse> GetStudent(GetStudentRequest request, ServerCallContext context)
    {
        var student = await dbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.Id);

        if (student is null) throw new RpcException(new Status(StatusCode.NotFound, "Student not found"));

        return new StudentResponse()
        {
            Id = student.Id,
            Course = student.Course,
            Faculty = student.Faculty,
            FullName = student.FullName,
            Group = student.Group,
            Specialty = student.Specialty
        };
    }
    
    public override async Task<StudentResponse> UpdateStudent(UpdateStudentRequest request, ServerCallContext context)
    {
        var student = await dbContext.Students.FindAsync(request.Id);
        if (student == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Student not found"));

        student.FullName = request.FullName;
        student.Faculty = request.Faculty;
        student.Specialty = request.Specialty;
        student.Group = request.Group;
        student.Course = request.Course;

        await dbContext.SaveChangesAsync();

        return new StudentResponse
        {
            Id = student.Id,
            FullName = student.FullName,
            Faculty = student.Faculty,
            Specialty = student.Specialty,
            Group = student.Group,
            Course = student.Course
        };
    }
    
    public override async Task<DeleteStudentResponse> DeleteStudent(DeleteStudentRequest request, ServerCallContext context)
    {
        var student = await dbContext.Students.FindAsync(request.Id);
        if (student == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Student not found"));

        dbContext.Students.Remove(student);
        await dbContext.SaveChangesAsync();

        return new DeleteStudentResponse { Success = true };
    }

    public override async Task GetStudentsStream(GetStudentsStreamRequest request, IServerStreamWriter<StudentResponse> responseStream, ServerCallContext context)
    {
        var students = dbContext.Students.AsAsyncEnumerable();

        await foreach (var student in students)
        {
            await responseStream.WriteAsync(new StudentResponse()
            {
                Id = student.Id,
                FullName = student.FullName,
                Faculty = student.Faculty,
                Group = student.Group,
                Course = student.Course,
                Specialty = student.Specialty
            });
        }
    }
}