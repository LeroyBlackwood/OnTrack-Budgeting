using SQLite;

namespace OnTrack_Budgeting.SqliteSerivce
{
    public interface ISqliteCon
    {
        SQLiteAsyncConnection Database { get; }

        Task<int> InsertAsync<T>(T entity);
        Task<List<T>> GetListAsync<T>(string propertyName, object value)
            where T : new();

        Task RunInTransactionAsync(Action<SQLiteConnection> action);

        Task<List<T>> GetListAsync<T>() where T : new();
    }
}
