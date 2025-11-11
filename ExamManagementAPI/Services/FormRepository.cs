using ExamManagementAPI.Data;
using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementAPI.Services
{
    public class FormRepository : IFormRepository
    {
        private readonly AppDbContext _context;
        public FormRepository(AppDbContext context) => _context = context;

        public async Task<Form> GetByIdAsync(int id)
        {
            var query = from f in _context.Forms
                        where f.Id == id
                        select f;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Form>> GetAllAsync(bool onlyActive = true)
        {
            var query = from f in _context.Forms
                        where !onlyActive || f.IsActive
                        select f;
            return await query.ToListAsync();
        }

        public async Task AddAsync(Form form) => await _context.Forms.AddAsync(form);
        public async Task UpdateAsync(Form form) => _context.Forms.Update(form);
        public async Task DeleteAsync(int id)
        {
            var form = await GetByIdAsync(id);
            if (form != null) _context.Forms.Remove(form);
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}