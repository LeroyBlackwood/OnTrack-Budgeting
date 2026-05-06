using OnTrack_Budgeting.ViewModels.BudgetVMs;

namespace OnTrack_Budgeting.Views.BudgetViews;

public partial class ViewExpense : ContentPage
{
	private readonly ViewExpenseVM _vm;
	public ViewExpense(ViewExpenseVM vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
	}
}