namespace ExamManagementAPI.DTOs
{
    public class PaymentDTOs
    {
        public record CreatePaymentDTO(int SubmissionId, string Provider, decimal Amount, string Currency);
    }
}
