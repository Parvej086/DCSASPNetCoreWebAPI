namespace ExamManagementAPI.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public Submission Submission { get; set; }
        public string Provider { get; set; }
        public string OrderId { get; set; }
        public string PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string Signature { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
