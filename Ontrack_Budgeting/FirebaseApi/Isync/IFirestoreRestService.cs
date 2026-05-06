using OnTrack_Budgeting.Models;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Isync
{

    // This interface defines the contract for
    // a service that interacts with Firebase Firestore
    public interface IFirestoreRestService
    {
        Task UpsertAsync<T>(string firebaseId, string collectionName, T entity, CancellationToken cancellationToken = default)
            where T : BaseEntity;

        Task<List<JsonElement>> ListDocumentsAsync(string firebaseId, string collectionName, CancellationToken cancellationToken = default);
    }
}
    