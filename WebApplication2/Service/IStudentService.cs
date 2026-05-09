using WebApplication2.DTOs;

namespace WebApplication2.Service;

public interface IStudentService
{
    Task<IEnumerable<StudentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<StudentDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<StudentResponse> AddAsync(CreateStudentRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}