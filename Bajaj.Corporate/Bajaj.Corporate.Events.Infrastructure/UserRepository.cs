using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _context;

        public UserRepository(DbContext context)
        {
            _context = context;
        }

        // Get All Users
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users
                .Include(u => u.Role)
                .ToListAsync();
        }

        // Get User Details
        public async Task<User?> GetUserDetails(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        // Register New User
        public async Task<User> RegisterNewUserAsync(User user)
        {
            // Hash the password using BCrypt
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            // Add user to database
            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return user;
        }

        // Delete User
        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
                return false;

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return true;
        }

        // Update User
        public async Task<User?> UpdateUser(int userId, User user)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (existingUser == null)
                return null;

            existingUser.UserName = user.UserName;
            existingUser.RoleId = user.RoleId;

            // Update password only when a new password is provided
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                existingUser.Password =
                    BCrypt.Net.BCrypt.HashPassword(user.Password);
            }

            await _context.SaveChangesAsync();

            return existingUser;
        }
    }
}