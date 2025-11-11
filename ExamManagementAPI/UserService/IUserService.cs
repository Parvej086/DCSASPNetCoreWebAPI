using ExamManagementAPI.Models;

namespace ExamManagementAPI.UserService
{
    public interface IUserService
    {
        Task<User> RegisterAsync(string name, string email, string password, string role);
        Task<User> LoginAsync(string email, string password);
        Task<User> UserGetByIdAsync(int userId);
        Task<bool> ResetPasswordAsync(string email, string oldPassword, string newPassword);
    }

}
