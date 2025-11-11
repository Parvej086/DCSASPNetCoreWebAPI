namespace ExamManagementAPI.DTOs
{
    public class SubmissionDtoss
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FormId { get; set; }
        public string AnswersJson { get; set; }
        public int? PaymentId { get; set; } // nullable, in case no payment
    }
}
