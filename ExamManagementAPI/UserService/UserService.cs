using ExamManagementAPI.Models;
using ExamManagementAPI.Repositories;

namespace ExamManagementAPI.UserService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        public UserService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task<User> RegisterAsync(string name, string email, string password, string role)
        {
            var existing = await _userRepo.GetByEmailAsync(email);
            if (existing != null) throw new Exception("Email already exists");

            var user = new User
            {
                Name = name,
                Email = email,
                Role = role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();
            return user;
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("Invalid credentials");
            return user;
        }
        public async Task<User> UserGetByIdAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("Invalid");
            return user;
        }
        public async Task<bool> ResetPasswordAsync(string email, string oldPassword, string newPassword)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null) return false;

            // Verify old password
            bool isOldPasswordValid = BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash);
            if (!isOldPasswordValid) return false;

            // Hash new password
            string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

            // Update and save
            user.PasswordHash = newHashedPassword;
            await _userRepo.UpdateAsync(user);
            await _userRepo.SaveChangesAsync();

            return true;
        }
    }
}
