using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contract
{
    public interface IUserRepository
    {
        // Get All Users
        Task<IEnumerable<User>> GetAllUsers();

        // Get User Details
        Task<User?> GetUserDetails(int userId);

        // Register New User
        Task<User> RegisterNewUserAsync(User user);

        // Delete User
        Task<bool> DeleteUser(int userId);

        // Update User
        Task<User?> UpdateUser(int userId, User user);
    }
}