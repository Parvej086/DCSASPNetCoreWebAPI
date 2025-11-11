using ExamManagementAPI.Models;

namespace ExamManagementAPI.Repositories
{
    public interface IFormRepository
    {
        Task<Form> GetByIdAsync(int id);
        Task<IEnumerable<Form>> GetAllAsync(bool onlyActive = true);
        Task AddAsync(Form form);
        Task UpdateAsync(Form form);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
