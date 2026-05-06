using CommunityToolkit.Maui.Views;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.ViewModels.BudgetVMs;
namespace OnTrack_Budgeting.Views.BudgetViews
{
    public partial class CategoryPopup : Popup
    {
        public CategoryPopup(SessionUser su, 
            IService<Category> categoryDb,
            SyncAllService syncAllService,
            Category? existingCategory = null
            )
        {
            InitializeComponent();
            BindingContext = new CategoryPopupVM(this, su, categoryDb, syncAllService, existingCategory);
        }
    }

}