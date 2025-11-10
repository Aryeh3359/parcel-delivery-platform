using MongoDB.Driver;
using ParcelBackend.Models;
using BCrypt.Net;

namespace ParcelBackend.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("parcelPlatform"); // same DB name as in MongoDB
            _users = database.GetCollection<User>("users");           // users collection
        }

        // 🔹 Create a new user (hash password first)
        public async Task CreateUserAsync(User user)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            await _users.InsertOneAsync(user);
        }

        // 🔹 Find a user by name
        public async Task<User?> GetUserByNameAsync(string name)
        {
            return await _users.Find(u => u.Name == name).FirstOrDefaultAsync();
        }

        // 🔹 Get all users (for admin / debugging)
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _users.Find(_ => true).ToListAsync();
        }
    }
}
