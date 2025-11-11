using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;
using static ExamManagementAPI.DTOs.PaymentDTOs;

namespace ExamManagementAPI.Services
{
    public interface IPaymentService
    {
        Task<Payment> CreatePaymentAsync(CreatePaymentDTO dto);
        Task<IEnumerable<Payment>> GetPaymentsBySubmissionAsync(int submissionId);
        Task<byte[]> GenerateReceiptAsync(int paymentId);
    }

    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly ISubmissionRepository _submissionRepo;

        public PaymentService(IPaymentRepository paymentRepo, ISubmissionRepository submissionRepo)
        {
            _paymentRepo = paymentRepo;
            _submissionRepo = submissionRepo;
        }

        public async Task<Payment> CreatePaymentAsync(CreatePaymentDTO dto)
        {
            try
            {
                var submission = await _submissionRepo.GetByIdAsync(dto.SubmissionId);
                if (submission == null) throw new Exception("Submission not found");

                var payment = new Payment
                {
                    SubmissionId = dto.SubmissionId,
                    Provider = dto.Provider,
                    OrderId = Guid.NewGuid().ToString(),
                    PaymentId = Guid.NewGuid().ToString(),
                    Signature = "TEST_SIGNATURE", // ✅ Add default
                    Amount = dto.Amount,
                    Currency = dto.Currency,
                    Status = "Success",
                    CreatedAt = DateTime.UtcNow
                };

                await _paymentRepo.AddAsync(payment);
                await _paymentRepo.SaveChangesAsync();
                return payment;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<Payment>> GetPaymentsBySubmissionAsync(int submissionId)
        {
            return await _paymentRepo.GetBySubmissionIdAsync(submissionId);
        }

        public async Task<byte[]> GenerateReceiptAsync(int paymentId)
        {
            var payment = await _paymentRepo.GetByIdAsync(paymentId);
            if (payment == null) throw new Exception("Payment not found");

            // Simple HTML for receipt
            string html = $@"
    <h1>Payment Receipt</h1>
    <p><strong>Payment ID:</strong> {payment.Id}</p>
    <p><strong>Submission ID:</strong> {payment.SubmissionId}</p>
    <p><strong>Amount:</strong> {payment.Amount} {payment.Currency}</p>
    <p><strong>Status:</strong> {payment.Status}</p>
    <p><strong>Date:</strong> {payment.CreatedAt:dd-MMM-yyyy HH:mm}</p>
    ";

            var renderer = new HtmlToPdf();
            var pdf = renderer.RenderHtmlAsPdf(html);

            return pdf.BinaryData; // returns byte array
        }
    }
}
