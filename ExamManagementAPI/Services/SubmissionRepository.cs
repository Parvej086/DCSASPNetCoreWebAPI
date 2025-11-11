using ExamManagementAPI.Data;
using ExamManagementAPI.DTOs;
using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ExamManagementAPI.Services
{
    public class SubmissionRepository : ISubmissionRepository
    {
        private readonly AppDbContext _context;
        public SubmissionRepository(AppDbContext context) => _context = context;

        public async Task<Submission> GetByIdAsync(int id)
        {
            var query = from s in _context.Submissions
                        where s.Id == id
                        select s;
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<SubmissionDtoss>> GetByFormIdAsync(int formId)
        {
            var query = from s in _context.Submissions
            where s.FormId == formId
                        select new SubmissionDtoss
                        {
                            Id = s.Id,
                            UserId = s.UserId,
                            FormId = s.FormId,
                            AnswersJson = s.AnswersJson,
                            PaymentId = s.Payments
                                .OrderByDescending(p => p.Id)
                                .Select(p => (int?)p.Id) // nullable if no payments
                                .FirstOrDefault()
                        };

            return await query.ToListAsync();
        }


        public async Task<IEnumerable<Submission>> GetByUserIdAsync(int userId)
        {
            var query = from s in _context.Submissions
                        where s.UserId == userId
                        select s;
            return await query.ToListAsync();
        }

        public async Task AddAsync(Submission submission) => await _context.Submissions.AddAsync(submission);
        public async Task UpdateAsync(Submission submission) => _context.Submissions.Update(submission);
        public async Task DeleteAsync(int id)
        {
            var s = await GetByIdAsync(id);
            if (s != null) _context.Submissions.Remove(s);
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
