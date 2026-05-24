using Data.Entities;

namespace Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User> CreateAsync(User user);
        Task<bool> ValidateCredentialsAsync(string username, string password);
    }
}