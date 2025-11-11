namespace ExamManagementAPI.DTOs
{
    public class UserDTOs
    {
        public record RegisterDTO(string Name, string Email, string Password);
        public record LoginDTO(string Email, string Password);
        public record ResetPasswordDTO(string Email, string OldPassword, string NewPassword);
    }
}
