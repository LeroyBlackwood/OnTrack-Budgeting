using OnTrack_Budgeting.ViewModels;

namespace OnTrack_Budgeting.Views;

public partial class RegistrationForm : ContentPage
{
	private readonly RegistrationVM _vm;
    public RegistrationForm(RegistrationVM vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
    }

    private async void OnEntryCompleted(object sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
            entry.Unfocus(); //This hides the keyboard
        }

        // Optional: Trigger your command (login, search, etc.)
         await _vm.SaveCommand.ExecuteAsync(null);
    }
}