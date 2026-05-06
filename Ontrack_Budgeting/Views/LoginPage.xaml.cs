using OnTrack_Budgeting.ViewModels.UserVMs;

namespace OnTrack_Budgeting.Views;

public partial class LoginPage : ContentPage
{
	private readonly LoginVM _vm;
    public LoginPage(LoginVM vm)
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
        await _vm.LoginCommand.ExecuteAsync(null);
    }

    private async void OnEntryResetCompleted(object sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
            entry.Unfocus(); // 🔥 This hides the keyboard
        }

        // Optional: Trigger your command (login, search, etc.)
        await _vm.ResetForgotPasswordCommand.ExecuteAsync(null);
    }
}