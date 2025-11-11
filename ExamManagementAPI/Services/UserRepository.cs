using ExamManagementAPI.Data;
using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementAPI.Services
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;

        public async Task<User> GetByIdAsync(int id)
        {
            var query = from u in _context.Users
                        where u.Id == id
                        select u;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            var query = from u in _context.Users
                        where u.Email == email
                        select u;
            return await query.FirstOrDefaultAsync();
        }

        public async Task AddAsync(User user) => await _context.Users.AddAsync(user);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task UpdateAsync(User user) => _context.Users.Update(user);
    }
}