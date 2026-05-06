using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SqliteSerivce;
using SQLite;

namespace OnTrack_Budgeting.Services
{
    public class DbInitializer : IDbInitializer
    {
        private readonly SQLiteAsyncConnection _db;

        public DbInitializer(ISqliteCon sqliteCon)
        {
            _db = sqliteCon.Database;
        }

        // This method creates tables for all entities and seeds default data if necessary.
        public async Task InitializeAsync()
        {
            //await _db.DropTableAsync<BudgetingPeriod>();
            await _db.CreateTableAsync<BudgetingPeriod>();
            await _db.CreateTableAsync<User>();
            //await _db.DropTableAsync<Login>();
            await _db.CreateTableAsync<Login>();

            //await _db.DropTableAsync<BudgetedAmount_>();
            await _db.CreateTableAsync<CategoryBudget>();
            await _db.CreateTableAsync<Category>();
            //await _db.DropTableAsync<Expense>();
            await _db.CreateTableAsync<Expense>();
            await _db.CreateTableAsync<IncomeSource_>();
            await _db.CreateTableAsync<Income>();


            await _db.CreateTableAsync<Country>();
            await _db.CreateTableAsync<State>();
            await _db.CreateTableAsync<Address>();

            await CreateDefaultDataAsync();
        }


        // This method checks if there are any countries in the database,
        // and if not, it seeds it with default countries and their states/provinces.
        private async Task CreateDefaultDataAsync()
        {
            var anyCountries = await _db.Table<Country>().CountAsync();
            if (anyCountries > 0)
                return;

            // Create Countries (Guid Id already exists because of BaseEntity)
            var jamaica = new Country { Name = "Jamaica", Code = "JM" };
            var canada = new Country { Name = "Canada", Code = "CA" };
            var usa = new Country { Name = "United States of America", Code = "US" };

            var states = new List<State>();

            // 🇯🇲 Jamaica – 14 Parishes
            states.AddRange(new[]
            {
                "Kingston", "Saint Andrew", "Saint Thomas",
                "Portland", "Saint Mary", "Saint Ann",
                "Trelawny", "Saint James", "Hanover",
                "Westmoreland", "Saint Elizabeth",
                "Manchester", "Clarendon", "Saint Catherine"
            }.Select(name => new State
            {
                Name = name,
                Abbreviation = name.Substring(0, Math.Min(3, name.Length)).ToUpper(),
                CountryId = jamaica.Id
            }));

            // 🇨🇦 Canada – Provinces & Territories
            states.AddRange(new[]
            {
                "Alberta", "British Columbia", "Manitoba",
                "New Brunswick", "Newfoundland and Labrador",
                "Nova Scotia", "Ontario", "Prince Edward Island",
                "Quebec", "Saskatchewan",
                "Northwest Territories", "Nunavut", "Yukon"
            }.Select(name => new State
            {
                Name = name,
                Abbreviation = name.Substring(0, Math.Min(3, name.Length)).ToUpper(),
                CountryId = canada.Id
            }));

            // 🇺🇸 USA – 50 States
            states.AddRange(new[]
            {
                "Alabama","Alaska","Arizona","Arkansas","California","Colorado","Connecticut",
                "Delaware","Florida","Georgia","Hawaii","Idaho","Illinois","Indiana","Iowa",
                "Kansas","Kentucky","Louisiana","Maine","Maryland","Massachusetts","Michigan",
                "Minnesota","Mississippi","Missouri","Montana","Nebraska","Nevada",
                "New Hampshire","New Jersey","New Mexico","New York","North Carolina",
                "North Dakota","Ohio","Oklahoma","Oregon","Pennsylvania","Rhode Island",
                "South Carolina","South Dakota","Tennessee","Texas","Utah","Vermont",
                "Virginia","Washington","West Virginia","Wisconsin","Wyoming"
            }.Select(name => new State
            {
                Name = name,
                Abbreviation = name.Length >= 2 ? name.Substring(0, 2).ToUpper() : name.ToUpper(),
                CountryId = usa.Id
            }));

            await _db.RunInTransactionAsync(tran =>
            {
                tran.Insert(jamaica);
                tran.Insert(canada);
                tran.Insert(usa);

                foreach (var state in states)
                    tran.Insert(state);
            });
        }
    }
}
