using OnTrack_Budgeting.FirebaseApi.FirebaseModels;

namespace OnTrack_Budgeting.FirebaseApi.Isync
{
    public interface IFirebaseAuthService
    {
        // This property holds the current authentication session,
        // which includes the ID token, refresh token, and other relevant information.
        FirebaseAuthSession? CurrentSession { get; }
        Task<FirebaseAuthSession> SignInAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<FirebaseAuthSession> SignUpAsync(string email, string password, CancellationToken cancellationToken = default);
        Task SendPasswordResetEmailAsync( string email, CancellationToken cancellationToken = default);
        Task<string> GetValidIdTokenAsync(CancellationToken cancellationToken = default);
        void SignOut();
    }
}
    