using Microsoft.EntityFrameworkCore;
using WebApplication2.DTOs;
using WebApplication2.Exceptions;
using WebApplication2.Infrastructure;
using WebApplication2.Models;

namespace WebApplication2.Service;

public class StudentService(DatabaseContext ctx) : IStudentService
{
    public async Task<IEnumerable<StudentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.Students.Select(st => new StudentResponse(
            st.Id,
            st.FirstName,
            st.LastName,
            st.Pesel,
            st.Phone
        )).ToListAsync(cancellationToken);
    }

    public async Task<StudentDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await ctx.Students
            .Where(e => e.Id == id)
            .Select(st => new StudentDetailsResponse(
                st.Id,
                st.FirstName,
                st.LastName,
                st.Pesel,
                st.Phone,
                st.StudentCourses.Select(sc => new CourseResponse(sc.CourseId, sc.Course.Name))
            )).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Student with id {id} not found");
    }

    public async Task<StudentResponse> AddAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = new Student
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Pesel = request.Pesel,
            Phone = request.Phone,
        };

        ctx.Add(student);
        await ctx.SaveChangesAsync(cancellationToken);
        
        return new StudentResponse(student.Id, student.FirstName, student.LastName, student.Pesel, student.Phone);
    }

    public async Task UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        // var student = await ctx.Students.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        // if (student is null)
        // {
        //     throw new NotFoundException($"Student with id {id} not found");
        // }
        //
        // student.FirstName = request.FirstName;
        // student.LastName = request.LastName;
        // student.Pesel = request.Pesel;
        // student.Phone = request.Phone;
        // await ctx.SaveChangesAsync(cancellationToken);

        int affectedRows = await ctx.Students.Where(e => e.Id == id)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(e => e.FirstName, request.FirstName)
                    .SetProperty(e => e.LastName, request.LastName)
                    .SetProperty(e => e.Pesel, request.Pesel)
                    .SetProperty(e => e.Phone, request.Phone),
                cancellationToken
            );

        if (affectedRows == 0)
        {
            throw new NotFoundException($"Student with id {id} not found");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        // var student = await ctx.Students.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        // if (student is null)
        // {
        //     throw new NotFoundException($"Student with id {id} not found");
        // }
        //
        // ctx.Students.Remove(student);
        // await ctx.SaveChangesAsync(cancellationToken);

        int affectedRows = await ctx.Students
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        
        if (affectedRows == 0)
        {
            throw new NotFoundException($"Student with id {id} not found");
        }
    }
}