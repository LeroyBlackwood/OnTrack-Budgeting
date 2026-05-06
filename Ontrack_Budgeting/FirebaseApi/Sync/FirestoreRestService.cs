using OnTrack_Budgeting.FirebaseApi.FirebaseModels;
using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public sealed class FirestoreRestService : IFirestoreRestService
    {
        private readonly HttpClient _httpClient;
        private readonly FirebaseOptions _options;
        private readonly IFirebaseAuthService _firebaseAuthService;

        public FirestoreRestService(HttpClient httpClient, FirebaseOptions options, IFirebaseAuthService firebaseAuthService)
        {
            _httpClient = httpClient;
            _options = options;
            _firebaseAuthService = firebaseAuthService;
        }

        // Save or Update a specific Firebase Record eg. FirebaseId = firebase localId,
        // collectionName = The name of the collection, entity = the data to be saved or updated
        public async Task UpsertAsync<T>(string firebaseId, string collectionName, T entity, CancellationToken cancellationToken = default)
            where T : BaseEntity
        {
            var token = await _firebaseAuthService.GetValidIdTokenAsync(cancellationToken);
            var url = BuildDocumentUrl(firebaseId, collectionName, entity.Id);

            var payload = new
            {
                fields = FirestoreValueBuilder.ToFirestoreFields(entity)
            };

            using var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Firestore upsert failed for {collectionName}/{entity.Id}: {content}");
        }


        // Get a list of documents from a specific collection for a given Firebase Document Id eg. FirebaseId = firebase localId, collectionName = The name of the collection
        public async Task<List<JsonElement>> ListDocumentsAsync(string firebaseId, string collectionName, CancellationToken cancellationToken = default)
        {
            var token = await _firebaseAuthService.GetValidIdTokenAsync(cancellationToken);
            var url = BuildCollectionUrl(firebaseId, collectionName);

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Firestore list failed for {collectionName}: {content}");

            using var doc = JsonDocument.Parse(content);
            if (!doc.RootElement.TryGetProperty("documents", out var documents))
                return new List<JsonElement>();

            return documents.EnumerateArray().Select(x => x.Clone()).ToList();
        }


        // Build the Firestore REST API URL for a collection under a specific Entity eg. users/{firebaseId}/collectionName
        private string BuildCollectionUrl(string firebaseId, string collectionName)
        {
            return $"https://firestore.googleapis.com/v1/projects/{_options.ProjectId}/databases/{_options.FirestoreDatabase}/documents/users/{firebaseId}/{collectionName}";
        }

        // Build the Firestore REST API URL for a specific document under a collection eg. users/{firebaseId}/collectionName/documentId
        private string BuildDocumentUrl(string firebaseId, string collectionName, string documentId)
        {
            return $"{BuildCollectionUrl(firebaseId, collectionName)}/{documentId}";
        }
    }
}
    