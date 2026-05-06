using SQLite;

namespace OnTrack_Budgeting.Models
{
    public abstract class BaseEntity
    {
        [PrimaryKey]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // Sync tracking
        public bool IsDirty { get; set; } = true;
        public DateTime? LastSyncedAtUtc { get; set; }
    }
}
