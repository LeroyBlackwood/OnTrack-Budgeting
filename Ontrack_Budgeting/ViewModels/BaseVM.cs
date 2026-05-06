using CommunityToolkit.Mvvm.ComponentModel;

namespace OnTrack_Budgeting.ViewModels
{
    public partial class BaseVM : ObservableObject
    {
        // Default date range for budgeting periods is the current month
        public DateTime defaultStartDate => new(DateTime.Today.Year, DateTime.Today.Month, 1);
        public DateTime defaultEndDate => new(DateTime.Today.Year, DateTime.Today.Month, DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
        
        
        [ObservableProperty] public bool isBusy;

        [ObservableProperty] public string title = string.Empty;
        [ObservableProperty] public string userId = string.Empty;
        [ObservableProperty] public string categoryId = string.Empty;
        [ObservableProperty] private int year = DateTime.Now.Year;
        [ObservableProperty] private int month = DateTime.Now.Month;

        [ObservableProperty] private string saveImage = "";

        [ObservableProperty] private string addBtn = "";
        [ObservableProperty] private string editbtn;
        [ObservableProperty] private string delbtn;
        [ObservableProperty] private string cancel_;
        [ObservableProperty] private string mBudget;
        [ObservableProperty] private string logout;

        [ObservableProperty] private string createperiod;
        [ObservableProperty] private string viewIncomeImage;
        [ObservableProperty] private string showPasswordImage, showConfirmPasswordImage;


        [ObservableProperty] private bool isActive = true;


        [ObservableProperty] private bool isCreating = false;
        public bool IsEditing => !IsCreating;

        [ObservableProperty] private bool isForm = false;
        public bool IsDisplaying => !IsForm;


        public BaseVM()
        {
            SaveImage = "save.jpg";
            AddBtn = "addnew.png";
            Editbtn = "editbtn.jpg";
            Delbtn = "delbtn.png";
            Createperiod = "createperiod.jpg";
            ViewIncomeImage = "showpassword.jpg";
            Cancel_ = "cancel.jpg";
            MBudget = "managebudget.jpg";
            Logout = "logout.jpg";
        }


        // Partial methods to trigger property changed notifications for dependent properties
        partial void OnIsCreatingChanged(bool value)
        {
            OnPropertyChanged(nameof(IsEditing));
        }

        // When IsForm changes, we also want to notify that IsDisplaying has changed
        partial void OnIsFormChanged(bool value)
        {
            OnPropertyChanged(nameof(IsDisplaying));
        }

    }
}
