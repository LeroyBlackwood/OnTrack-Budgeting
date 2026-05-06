using CommunityToolkit.Maui.Views;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.ViewModels.BudgetVMs;

namespace OnTrack_Budgeting.Views.BudgetViews;

public partial class BudgetingAmtPopup : Popup
{
    public BudgetingAmtPopup(SessionUser su,
        IService<CategoryBudget> budgetingAmtDb,
        PeriodBudgetInfoDto cat, IService<Category> categoryDb,
        IBudgetedAmtService budgetedAmtService,
        IService<BudgetingPeriod> budgetingPeriodDb,
        SyncAllService syncAllService)
    {
        InitializeComponent();
        BindingContext = new BudgetingAmtPopupVM(this, su, budgetingPeriodDb, budgetingAmtDb, cat,
            categoryDb, syncAllService);
    }
}
        