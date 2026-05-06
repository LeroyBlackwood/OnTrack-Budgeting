namespace OnTrack_Budgeting.FirebaseApi.FirebaseModels
{
    // This class represents the authentication session information returned
    // by Firebase after a successful login or token refresh.
    public sealed class FirebaseAuthSession
    {
        public string IdToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string LocalId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc.AddMinutes(-500);
    }
}
    