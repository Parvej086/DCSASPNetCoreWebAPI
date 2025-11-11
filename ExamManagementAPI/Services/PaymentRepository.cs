using ExamManagementAPI.Data;
using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementAPI.Services
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;
        public PaymentRepository(AppDbContext context) => _context = context;

        public async Task<Payment> GetByIdAsync(int id)
        {
            var query = from p in _context.Payments
                        where p.Id == id
                        select p;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Payment>> GetBySubmissionIdAsync(int submissionId)
        {
            var query = from p in _context.Payments
                        where p.SubmissionId == submissionId
                        select p;
            return await query.ToListAsync();
        }

        public async Task AddAsync(Payment payment) => await _context.Payments.AddAsync(payment);
        public async Task UpdateAsync(Payment payment) => _context.Payments.Update(payment);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}