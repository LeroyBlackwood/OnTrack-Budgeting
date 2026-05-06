using OnTrack_Budgeting.ViewModels;

namespace OnTrack_Budgeting.Views;

public partial class ManageBudgetPage : ContentPage
{
	public ManageBudgetPage(ManageBudgetViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

}