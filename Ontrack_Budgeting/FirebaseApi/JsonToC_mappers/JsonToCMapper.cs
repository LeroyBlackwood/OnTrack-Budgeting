using OnTrack_Budgeting.FirebaseApi.Sync;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.JsonToC_mappers
{
    public interface IFirestoreEntityMapper<T>
    {
        /// <summary>
        /// Converts a Firestore REST document into a strongly-typed entity.
        /// </summary>
        T FromFirestore(JsonElement document);

        /// <summary>
        /// Converts an entity into a Firestore document ID.
        /// Useful if you want custom ID logic.
        /// </summary>
        //string GetDocumentId(T entity);
    }


    // This class provides helper methods for mapping Firestore
    // document JSON to C# entities.
    public static class FirestoreMapperHelper
    {
        public static string GetId(JsonElement document)
        {
            return document.GetProperty("name")
                           .GetString()?
                           .Split('/')
                           .Last() ?? Guid.NewGuid().ToString();
        }
    }


    // Each of the following mapper classes implements the
    // IFirestoreEntityMapper<T> interface for a specific entity type.
    public class ExpenseMapper : IFirestoreEntityMapper<Expense>
    {
        public Expense FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new Expense
            {
                Id = FirestoreMapperHelper.GetId(document),

                BudgetedAmountId = FirestoreDocumentParser.GetString(fields, "BudgetedAmountId"),
                ExpenseDate = FirestoreDocumentParser.GetDateTime(fields, "ExpenseDate"),
                ExpenseNote = FirestoreDocumentParser.GetString(fields, "ExpenseNote") ?? "",
                Amount = FirestoreDocumentParser.GetDecimal(fields, "Amount"),

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),

                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public class IncomeMapper : IFirestoreEntityMapper<Income>
    {
        public Income FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new Income
            {
                Id = FirestoreMapperHelper.GetId(document),

                IncomeSourceId = FirestoreDocumentParser.GetString(fields, "IncomeSourceId") ?? "",
                Amount = FirestoreDocumentParser.GetDecimal(fields, "Amount"),
                IncomeDate = FirestoreDocumentParser.GetDateTime(fields, "IncomeDate"),
                BudgetPeriodId = FirestoreDocumentParser.GetString(fields, "BudgetPeriodId") ?? "",

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),

                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public class BudgetingPeriodMapper : IFirestoreEntityMapper<BudgetingPeriod>
    {
        public BudgetingPeriod FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new BudgetingPeriod
            {
                Id = FirestoreMapperHelper.GetId(document),

                UserId = FirestoreDocumentParser.GetString(fields, "UserId") ?? "",
                PeriodStart = FirestoreDocumentParser.GetDateTime(fields, "PeriodStart"),
                PeriodEnd = FirestoreDocumentParser.GetDateTime(fields, "PeriodEnd"),

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),

                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public class CategoryMapper : IFirestoreEntityMapper<Category>
    {
        public Category FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new Category
            {
                Id = FirestoreMapperHelper.GetId(document),

                UserId = FirestoreDocumentParser.GetString(fields, "UserId"),
                CategoryName = FirestoreDocumentParser.GetString(fields, "CategoryName") ?? "",
                Note = FirestoreDocumentParser.GetString(fields, "Note") ?? "",

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),

                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class UserMapper : IFirestoreEntityMapper<User>
    {
        public User FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new User
            {
                Id = FirestoreMapperHelper.GetId(document),

                FirstName = FirestoreDocumentParser.GetString(fields, "FirstName") ?? "",
                MiddleName = FirestoreDocumentParser.GetString(fields, "MiddleName") ?? "",
                LastName = FirestoreDocumentParser.GetString(fields, "LastName") ?? "",
                ProfilePictureUrl = FirestoreDocumentParser.GetString(fields, "ProfilePictureUrl"),
                PasswordHash = FirestoreDocumentParser.GetString(fields, "PasswordHash") ?? "",
                Age = FirestoreDocumentParser.GetInt(fields, "Age"),
                PhoneNumber = FirestoreDocumentParser.GetString(fields, "PhoneNumber"),
                Email = FirestoreDocumentParser.GetString(fields, "Email"),
                AddressId = FirestoreDocumentParser.GetString(fields, "AddressId"),

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class IncomeSourceMapper : IFirestoreEntityMapper<IncomeSource_>
    {
        public IncomeSource_ FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new IncomeSource_
            {
                Id = FirestoreMapperHelper.GetId(document),

                UserId = FirestoreDocumentParser.GetString(fields, "UserId"),
                SourceName = FirestoreDocumentParser.GetString(fields, "SourceName") ?? "",

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class CategoryBudgetMapper : IFirestoreEntityMapper<CategoryBudget>
    {
        public CategoryBudget FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new CategoryBudget
            {
                Id = FirestoreMapperHelper.GetId(document),

                BudgetPeriodId = FirestoreDocumentParser.GetString(fields, "BudgetPeriodId") ?? "",
                CategoryId = FirestoreDocumentParser.GetString(fields, "CategoryId") ?? "",
                BudgetAmount = FirestoreDocumentParser.GetDecimal(fields, "BudgetAmount"),

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class AddressMapper : IFirestoreEntityMapper<Address>
    {
        public Address FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new Address
            {
                Id = FirestoreMapperHelper.GetId(document),

                Street1 = FirestoreDocumentParser.GetString(fields, "Street1") ?? "",
                Street2 = FirestoreDocumentParser.GetString(fields, "Street2") ?? "",
                City = FirestoreDocumentParser.GetString(fields, "City") ?? "",
                StateId = FirestoreDocumentParser.GetString(fields, "StateId") ?? "",

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class CountryMapper : IFirestoreEntityMapper<Country>
    {
        public Country FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new Country
            {
                Id = FirestoreMapperHelper.GetId(document),

                Name = FirestoreDocumentParser.GetString(fields, "Name") ?? "",
                Code = FirestoreDocumentParser.GetString(fields, "Code") ?? "",

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class StateMapper : IFirestoreEntityMapper<State>
    {
        public State FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);

            return new State
            {
                Id = FirestoreMapperHelper.GetId(document),

                Name = FirestoreDocumentParser.GetString(fields, "Name") ?? "",
                Abbreviation = FirestoreDocumentParser.GetString(fields, "Abbreviation") ?? "",
                CountryId = FirestoreDocumentParser.GetString(fields, "CountryId") ?? "",

                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),

                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
    public sealed class LoginMapper : IFirestoreEntityMapper<Login>
    {
        public Login FromFirestore(JsonElement document)
        {
            var fields = FirestoreDocumentParser.ReadFields(document);
            return new Login
            {
                Id = FirestoreMapperHelper.GetId(document),
                UserId = FirestoreDocumentParser.GetString(fields, "UserId") ?? "",
                CreatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "CreatedAtUtc"),
                UpdatedAtUtc = FirestoreDocumentParser.GetDateTime(fields, "UpdatedAtUtc"),
                IsDeleted = FirestoreDocumentParser.GetBool(fields, "IsDeleted"),
                IsActive = FirestoreDocumentParser.GetBool(fields, "IsActive"),
                IsDirty = false,
                LastSyncedAtUtc = DateTime.UtcNow
            };
        }
    }
}
