using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service
{
    public class UsersService
    {
        private readonly IUserRepository _userRepository;

        public UsersService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Get All Users
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _userRepository.GetAllUsers();
        }

        // Get User Details
        public async Task<User?> GetUserDetails(int userId)
        {
            return await _userRepository.GetUserDetails(userId);
        }

        // Register New User
        public async Task<User> RegisterNewUserAsync(User user)
        {
            return await _userRepository.RegisterNewUserAsync(user);
        }

        // Delete User
        public async Task<bool> DeleteUser(int userId)
        {
            return await _userRepository.DeleteUser(userId);
        }

        // Update User
        public async Task<User?> UpdateUser(int userId, User user)
        {
            return await _userRepository.UpdateUser(userId, user);
        }
    }
}