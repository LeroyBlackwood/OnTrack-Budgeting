using System.Text.Json.Serialization;

namespace OnTrack_Budgeting.FirebaseApi.FirebaseModels
{
    // This class represents the response received
    // from Firebase when refreshing an authentication token.
    public sealed class FirebaseRefreshTokenResponse
    {
        [JsonPropertyName("id_token")]
        public string IdToken { get; set; } = string.Empty;

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public string ExpiresIn { get; set; } = "3600";
    }
}
    