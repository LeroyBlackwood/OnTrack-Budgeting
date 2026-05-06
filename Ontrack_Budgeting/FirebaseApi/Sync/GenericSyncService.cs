using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.Models;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public sealed class GenericSyncService<T> where T : BaseEntity, new()
    {
        private readonly ISyncableRepository<T> _repository;
        private readonly IFirestoreRestService _firestoreRestService;
        private readonly IServiceProvider _serviceProvider;

        public GenericSyncService(ISyncableRepository<T> repository,
            IFirestoreRestService firestoreRestService,
            IServiceProvider serviceProvider)
        {
            _repository = repository;
            _firestoreRestService = firestoreRestService;
            _serviceProvider = serviceProvider;

        }


        // This method is responsible for pushing all dirty records of type T to Firebase Firestore.
        // It retrieves the dirty items from the local repository, updates their timestamps, and then uses the Firestore REST service to upsert each item into the appropriate collection in Firestore.
        // After successfully pushing each item, it marks the item as synced in the local repository.
        public async Task PushDirtyAsync(string firebaseUID, CancellationToken cancellationToken = default)
        {
            // Retrieve all dirty items of type T from the local repository.
            var dirtyItems = await _repository.GetDirtyAsync();
            if (dirtyItems ==null || dirtyItems.Count == 0)
                return;

            // Get the collection name for type T using the EntityCollectionMap.
            var collectionName = EntityCollectionMap.GetCollectionName<T>();

            // Iterate through each dirty item, update its timestamp, and upsert it to Firestore.
            foreach (var item in dirtyItems)
            {
                item.UpdatedAtUtc = DateTime.UtcNow;
                await _firestoreRestService.UpsertAsync(firebaseUID, collectionName, item, cancellationToken);
                await _repository.MarkSyncedAsync(item.Id, DateTime.UtcNow);
            }
        }



        // Pulls data from Firestore for the specified user and updates the local repository
        public async Task PullAsync(string firebaseUid, CancellationToken cancellationToken = default)
        {

            var collectionName = EntityCollectionMap.GetCollectionName<T>();

            var documents = await _firestoreRestService.ListDocumentsAsync(
                firebaseUid,
                collectionName,
                cancellationToken);

            foreach (var document in documents)
            {
                var entity = EntityCollectionMap.MapFromCollection(collectionName, document, _serviceProvider) as T;

                if (entity == null)
                {
                    continue;
                }

                entity.IsDirty = true;
                entity.LastSyncedAtUtc = DateTime.UtcNow;
                entity.UpdatedAtUtc = DateTime.UtcNow;

                await _repository.InsertOrReplaceAsync(entity);
            }
        }
    }
}
    