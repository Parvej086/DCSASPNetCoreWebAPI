namespace ExamManagementAPI.Models
{
    public class Submission
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int FormId { get; set; }
        public Form Form { get; set; }
        public string AnswersJson { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
