using OnTrack_Budgeting.ViewModels.BudgetVMs;

namespace OnTrack_Budgeting.Views.IncomeViews;

public partial class ViewIncome : ContentPage
{
	private readonly ViewIncomeVM _vm;
    public ViewIncome(ViewIncomeVM vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
	}

    private async void OnEntryCompleted(object sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
            entry.Unfocus(); // 🔥 This hides the keyboard
        }

        // Optional: Trigger your command (login, search, etc.)
        await _vm.SaveIncomeCommand.ExecuteAsync(null);
    }
}