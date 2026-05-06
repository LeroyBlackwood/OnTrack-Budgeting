using OnTrack_Budgeting.FirebaseApi.FirebaseModels;
using OnTrack_Budgeting.FirebaseApi.Isync;
using System.Net.Http.Json;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public sealed class FirebaseAuthService : IFirebaseAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly FirebaseOptions _options;

        public FirebaseAuthSession? CurrentSession { get; private set; }
        public FirebaseAuthService(HttpClient httpClient, FirebaseOptions options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        // Sign in an existing user with email and password
        public async Task<FirebaseAuthSession> SignInAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={_options.ApiKey}";
            var payload = new
            {
                email,
                password,
                returnSecureToken = true
            };

            using var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
               return new FirebaseAuthSession();

            var result = JsonSerializer.Deserialize<FirebaseSignInResponse>(content)
                         ?? new FirebaseSignInResponse();

            CurrentSession = ToSession(result);
            return CurrentSession;
        }

        // Sign up a new user with email and password
        public async Task<FirebaseAuthSession> SignUpAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={_options.ApiKey}";
            var payload = new
            {
                email,
                password,
                returnSecureToken = true
            };

            using var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Firebase sign-up failed: {content}");

            var result = JsonSerializer.Deserialize<FirebaseSignInResponse>(content)
                         ?? throw new InvalidOperationException("Could not deserialize Firebase sign-up response.");

            CurrentSession = ToSession(result);
            return CurrentSession;
        }


        // Send a password reset email to the specified address
        public async Task SendPasswordResetEmailAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key={_options.ApiKey}";

            var payload = new
            {
                requestType = "PASSWORD_RESET",
                email = email
            };

            using var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Password reset failed\n" +
                    $"Unable to send password reset email: {content}", "Ok");
                return;
            }
            await Shell.Current.DisplayAlertAsync("Email Send",
                "An email to reset your password was sent to your email address.",
                "Ok");

        }

        // Get a valid ID token, refreshing if necessary
        public async Task<string> GetValidIdTokenAsync(CancellationToken cancellationToken = default)
        {
            if (CurrentSession == null)
                throw new InvalidOperationException("No Firebase session is available.");

            if (!CurrentSession.IsExpired)
                return CurrentSession.IdToken;

            var url = $"https://securetoken.googleapis.com/v1/token?key={_options.ApiKey}";
            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = CurrentSession.RefreshToken
            };

            using var response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(form), cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Firebase token refresh failed: {content}");

            var refreshed = JsonSerializer.Deserialize<FirebaseRefreshTokenResponse>(content)
                            ?? throw new InvalidOperationException("Could not deserialize refresh token response.");

            CurrentSession.IdToken = refreshed.IdToken;
            CurrentSession.RefreshToken = refreshed.RefreshToken;
            CurrentSession.LocalId = refreshed.UserId;
            CurrentSession.ExpiresAtUtc = DateTime.UtcNow.AddSeconds(int.TryParse(refreshed.ExpiresIn, out var seconds) ? seconds : 3600);

            return CurrentSession.IdToken;
        }

        // Sign out the current user
        public void SignOut()
        {
            CurrentSession = null;
        }

        // Helper method to convert FirebaseSignInResponse to FirebaseAuthSession
        private static FirebaseAuthSession ToSession(FirebaseSignInResponse result)
        {
            return new FirebaseAuthSession
            {
                IdToken = result.IdToken,
                RefreshToken = result.RefreshToken,
                LocalId = result.LocalId,
                Email = result.Email,
                ExpiresAtUtc = DateTime.UtcNow.AddSeconds(int.TryParse(result.ExpiresIn, out var seconds) ? seconds : 3600)
            };
        }
    }
}
    