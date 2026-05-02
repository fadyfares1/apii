using UserManagementApi.Models;
using System.Collections.Concurrent;

namespace UserManagementApi.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<bool> UpdateAsync(Guid id, User user);
        Task<bool> DeleteAsync(Guid id);
    }

    public class UserService : IUserService
    {
        private readonly ConcurrentDictionary<Guid, User> _users = new();

        public async Task<IEnumerable<User>> GetAllAsync() => await Task.FromResult(_users.Values);

        public async Task<User?> GetByIdAsync(Guid id) => await Task.FromResult(_users.GetValueOrDefault(id));

        public async Task<User> CreateAsync(User user)
        {
            user.Id = Guid.NewGuid();
            _users[user.Id] = user;
            return await Task.FromResult(user);
        }

        public async Task<bool> UpdateAsync(Guid id, User user)
        {
            if (!_users.ContainsKey(id)) return false;
            user.Id = id;
            _users[id] = user;
            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteAsync(Guid id) => await Task.FromResult(_users.TryRemove(id, out _));
    }
}