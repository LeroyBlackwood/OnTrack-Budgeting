using OnTrack_Budgeting.Models;

namespace OnTrack_Budgeting.IServices
{
    // Service class to handle user login operations
    public interface ILoginService
    {
        Task<User?> LoginAsync(string username, string password);

        Task<User?> GetUserByEmail(string email);

        Task<int> UpdateUser(User user);
    }
}
