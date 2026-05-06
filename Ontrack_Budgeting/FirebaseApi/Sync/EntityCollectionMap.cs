using OnTrack_Budgeting.FirebaseApi.JsonToC_mappers;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using System.Net.Http.Json;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    // This class provides a mapping from entity types to their corresponding Firestore collection names.
    public static class EntityCollectionMap
    {
        // Get the Firestore collection name for a given entity type
        public static string GetCollectionName<T>() where T : BaseEntity
        {

            try
            {
                var type = typeof(T);

                if (type == typeof(User)) return "profiles";
                if (type == typeof(Address)) return "addresses";
                if (type == typeof(BudgetingPeriod)) return "budgetingPeriods";
                if (type == typeof(IncomeSource_)) return "incomeSources";
                if (type == typeof(Income)) return "incomes";
                if (type == typeof(Category)) return "categories";
                if (type == typeof(CategoryBudget)) return "categoryBudgets";
                if (type == typeof(Expense)) return "expenses";
                if (type == typeof(State)) return "states";
                if (type == typeof(Country)) return "countries";
                if (type == typeof(Login)) return "logins";
            }catch(Exception ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"Error determining collection name: {ex.Message}");
            }
            return "";

        }

        // Map a Firestore document to the corresponding entity type based on the collection name
        public static object MapFromCollection(string collectionName, JsonElement document, IServiceProvider serviceProvider)
        {
            return collectionName switch
            {
                "profiles" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<User>>().FromFirestore(document),
                "addresses" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<Address>>().FromFirestore(document),
                "budgetingPeriods" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<BudgetingPeriod>>().FromFirestore(document),
                "incomeSources" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<IncomeSource_>>().FromFirestore(document),
                "incomes" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<Income>>().FromFirestore(document),
                "categories" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<Category>>().FromFirestore(document),
                "categoryBudgets" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<CategoryBudget>>().FromFirestore(document),
                "expenses" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<Expense>>().FromFirestore(document),
                "states" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<State>>().FromFirestore(document),
                "countries" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<Country>>().FromFirestore(document),
                "logins" => serviceProvider.GetRequiredService<IFirestoreEntityMapper<Login>>().FromFirestore(document),

                 _ => throw new InvalidOperationException($"Unknown collection name: {collectionName}")
            };
        }
    }
}
    