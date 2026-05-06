using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.Models;
using SQLite;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    //  A repository implementation for SQLite that supports synchronization with Firebase Firestore.
    public sealed class SqliteSyncableRepository<T> : ISyncableRepository<T> where T : BaseEntity, new()
    {
        private readonly SQLiteAsyncConnection _db;

        public SqliteSyncableRepository(SQLiteAsyncConnection db)
        {
            _db = db;
        }

        // Retrieves all entities of type T from the SQLite database.
        public Task<List<T>> GetAllAsync()
        {
            return _db.Table<T>().ToListAsync();
        }

        // Retrieves a single entity of type T by its unique identifier from the SQLite database.
        public Task<T?> GetByIdAsync(string id)
        {
            return _db.Table<T>().Where(x => x.Id == id).FirstOrDefaultAsync()!;
        }

        // Retrieves all entities of type T that are marked as dirty (modified) from the
        // SQLite database.
        public Task<List<T>> GetDirtyAsync()
        {
            return _db.Table<T>().Where(x => x.IsDirty).ToListAsync();
        }

        // Inserts a new entity or replaces an existing entity of type T in the SQLite
        // database. It also updates the UpdatedAtUtc timestamp and marks the entity as dirty.
        public Task InsertOrReplaceAsync(T entity)
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.IsDirty = true;
            return _db.InsertOrReplaceAsync(entity);
        }

        // Marks an entity of type T as synced by setting its IsDirty flag to false and updating
        // the LastSyncedAtUtc and UpdatedAtUtc timestamps in the SQLite database.
        public async Task MarkSyncedAsync(string id, DateTime syncedAtUtc)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
                return;

            entity.IsDirty = false;
            entity.LastSyncedAtUtc = syncedAtUtc;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            await _db.InsertOrReplaceAsync(entity);
        }
    }
}
    