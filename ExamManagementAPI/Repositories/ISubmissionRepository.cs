using ExamManagementAPI.DTOs;
using ExamManagementAPI.Models;

namespace ExamManagementAPI.Repositories
{
    public interface ISubmissionRepository
    {
        Task<Submission> GetByIdAsync(int id);
        Task<IEnumerable<SubmissionDtoss>> GetByFormIdAsync(int formId);
        Task<IEnumerable<Submission>> GetByUserIdAsync(int userId);
        Task AddAsync(Submission submission);
        Task UpdateAsync(Submission submission);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
