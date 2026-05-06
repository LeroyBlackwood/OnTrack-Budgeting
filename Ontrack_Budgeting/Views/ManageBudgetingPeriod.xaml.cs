using OnTrack_Budgeting.ViewModels;

namespace OnTrack_Budgeting.Views;

public partial class ManageBudgetingPeriod : ContentPage
{
	private readonly ManageBudgetingPeriodVm _vm;
    public ManageBudgetingPeriod(ManageBudgetingPeriodVm vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
    }
}