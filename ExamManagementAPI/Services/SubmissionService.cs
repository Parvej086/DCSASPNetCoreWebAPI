using ExamManagementAPI.DTOs;
using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using static ExamManagementAPI.DTOs.SubmissionDTOs;

namespace ExamManagementAPI.Services
{
    public interface ISubmissionService
    {
        Task<Submission> SubmitFormAsync(CreateSubmissionDTO dto, int userId);
        Task<IEnumerable<Submission>> GetUserSubmissionsAsync(int userId);
        Task<IEnumerable<SubmissionDtoss>> GetFormSubmissionsAsync(int formId);
        Task<Submission> GetSubmissionByIdAsync(int id);
    }

    public class SubmissionService : ISubmissionService
    {
        private readonly ISubmissionRepository _submissionRepo;
        private readonly IFormRepository _formRepo;

        public SubmissionService(ISubmissionRepository submissionRepo, IFormRepository formRepo)
        {
            _submissionRepo = submissionRepo;
            _formRepo = formRepo;
        }

        public async Task<Submission> SubmitFormAsync(CreateSubmissionDTO dto, int userId)
        {
            try
            {
                var form = await _formRepo.GetByIdAsync(dto.FormId);
                if (form == null || !form.IsActive) throw new Exception("Form not available");

                var submission = new Submission
                {
                    FormId = dto.FormId,
                    UserId = userId,
                    AnswersJson = dto.AnswersJson,
                    Status = "Submitted",
                    CreatedAt = DateTime.UtcNow
                };

                await _submissionRepo.AddAsync(submission);
                await _submissionRepo.SaveChangesAsync();
                return submission;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Submission>> GetUserSubmissionsAsync(int userId)
        {
            return await _submissionRepo.GetByUserIdAsync(userId);
        }

        public async Task<IEnumerable<SubmissionDtoss>> GetFormSubmissionsAsync(int formId)
        {
            return await _submissionRepo.GetByFormIdAsync(formId);
        }

        public async Task<Submission> GetSubmissionByIdAsync(int id)
        {
            var sub = await _submissionRepo.GetByIdAsync(id);
            if (sub == null) throw new Exception("Submission not found");
            return sub;
        }
    }

}
