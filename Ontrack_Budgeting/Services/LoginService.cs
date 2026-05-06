using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.SqliteSerivce;

namespace OnTrack_Budgeting.Services
{
    public class LoginService : ILoginService
    {
        private readonly ISqliteCon _db;

        public LoginService(ISqliteCon db)
        {
            _db = db;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            var get = await _db.GetListAsync<User>("Email", email);

            return get.FirstOrDefault();
        }

        // The LoginAsync method handles the user login process. It first checks if the provided username and password are valid (not null or whitespace).
        // Then, it retrieves the user from the database based on the username or email.
        // If the user is found, it checks for any existing login attempts and updates the login attempt record accordingly.
        // If the login is successful, it resets the login attempt count and returns the user;
        // otherwise, it increments the login attempt count and may lock the account after a certain number of failed attempts.
        public async Task<User?> LoginAsync(string userEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(userEmail) || string.IsNullOrWhiteSpace(password))
                return null;

            var u = await _db.Database.Table<User>().ToListAsync();
            var user = u.FirstOrDefault(x => x.Email == userEmail);

            if (user == null)
                return null;

            var l = await _db.Database.Table<Login>().ToListAsync();
            var loginAttempt = l.FirstOrDefault(x => x.UserId == user.Id);

            if (loginAttempt == null)
            {
                loginAttempt = new Login
                {
                    UserId = user.Id,
                    LastAttemped = DateTime.UtcNow,
                    IsLoginSuccessful = false,
                    IsLockedOut = false,
                    LoginAttempts = 0
                };

                await _db.Database.InsertAsync(loginAttempt);
            }

            if (loginAttempt.IsLockedOut || loginAttempt.LoginAttempts >= 3)
            {
                loginAttempt.IsLockedOut = true;
                loginAttempt.IsLoginSuccessful = false;
                loginAttempt.LastAttemped = DateTime.UtcNow;

                await _db.Database.UpdateAsync(loginAttempt);
                return null;
            }

            var isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            loginAttempt.LastAttemped = DateTime.UtcNow;

            if (!isValid)
            {
                loginAttempt.IsLoginSuccessful = false;
                loginAttempt.LoginAttempts += 1;
                loginAttempt.IsLockedOut = loginAttempt.LoginAttempts >= 3;

                await _db.Database.UpdateAsync(loginAttempt);
                return null;
            }

            loginAttempt.IsLoginSuccessful = true;
            loginAttempt.LoginAttempts = 0;
            loginAttempt.IsLockedOut = false;

            int result = await _db.Database.UpdateAsync(loginAttempt);

            return user;
        }

        public Task<int> UpdateUser(User user) => 
            _db.Database.UpdateAsync(user);
        
    }
}