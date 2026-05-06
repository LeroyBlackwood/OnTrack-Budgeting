using SQLite;
using System.Linq.Expressions;

namespace OnTrack_Budgeting.SqliteSerivce
{

    public class SqliteCon : ISqliteCon
    {
        private readonly SQLiteAsyncConnection _db;

        public SQLiteAsyncConnection Database => _db;

        // Constructor initializes the SQLite connection
        public SqliteCon()
        {
            //var path = "../../../../budget.db";
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "budget.db"
            );

            _db = new SQLiteAsyncConnection(dbPath);

            System.Diagnostics.Debug.WriteLine($"SQLite DB Path: {dbPath}");
            System.Diagnostics.Debug.WriteLine(File.Exists(dbPath)
                ? "SQLite DB EXISTS"
                : "SQLite DB NOT FOUND");
        }

        public Task<int> InsertAsync<T>(T entity) => _db.InsertAsync(entity);


        public Task<List<T>> GetListAsync<T>() where T : new()
            => _db.Table<T>().ToListAsync();

        // New method to get list based on property name and value
        public Task<List<T>> GetListAsync<T>(string propertyName, object value)
            where T : new()
        {
            var predicate = BuildEqualsPredicate<T>(propertyName, value);
            return _db.Table<T>().Where(predicate).ToListAsync();
        }

        // Helper method to build a predicate like: e => e.Property == value
        private static Expression<Func<T, bool>> BuildEqualsPredicate<T>(string propertyName, object value)
        {
            var param = Expression.Parameter(typeof(T), "e");

            // e.Property
            var prop = typeof(T).GetProperty(propertyName)
                       ?? throw new ArgumentException($"Type {typeof(T).Name} has no property '{propertyName}'");

            var left = Expression.Property(param, prop);

            // Convert value to the property type (handles string/int/Guid/etc.)
            object? converted = value;
            if (value != null && prop.PropertyType != value.GetType())
            {
                var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                converted = targetType == typeof(Guid)
                    ? Guid.Parse(value.ToString()!)
                    : Convert.ChangeType(value, targetType);
            }

            var right = Expression.Constant(converted, prop.PropertyType);

            // e.Property == value
            var body = Expression.Equal(left, right);

            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        public Task RunInTransactionAsync(Action<SQLiteConnection> action)
            => _db.RunInTransactionAsync(action);
    }
}
