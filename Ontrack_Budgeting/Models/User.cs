using SQLite;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.Models.AddressModel;

namespace OnTrack_Budgeting.Models
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? ProfilePictureUrl { get; set; }
        public string PasswordHash { get; set; } = string.Empty;

        public int Age { get; set; }

        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        public string? AddressId { get; set; }
        [Ignore]public Address? Address { get; set; }

        [Ignore]
        public string Username =>
            $"{FirstName.FirstOrDefault().ToString().ToLower()}{LastName.ToLower()}";

        [Ignore] public ICollection<Category> Categories { get; set; } =  [];
        [Ignore] public ICollection<IncomeSource_> IncomeSources { get; set; } = [];
        [Ignore] public ICollection<BudgetingPeriod> BudgetingPeriods { get; set; } = [];

    }
    public class Login : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public DateTime LastAttemped { get; set; } = DateTime.MinValue;
        public bool IsLoginSuccessful { get; set; } = false;

        public bool IsLockedOut { get; set; } = false;
        public int LoginAttempts { get; set; } = 0;
    }
}
