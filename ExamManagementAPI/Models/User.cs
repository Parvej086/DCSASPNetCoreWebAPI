namespace ExamManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }  // "User" or "Admin"
        public ICollection<Form> Forms { get; set; }
        public ICollection<Submission> Submissions { get; set; }
    }
}
