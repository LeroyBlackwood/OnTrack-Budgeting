using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.Views;

namespace OnTrack_Budgeting.ViewModels
{
    public partial class BufferVm : BaseVM
    {
        private readonly SessionUser _su;

        public BufferVm(SessionUser su)
        {
            _su = su;
        }

        [RelayCommand]
        private async Task Router()
        {
            if (string.IsNullOrWhiteSpace(_su.Id))
            {
                await Shell.Current.GoToAsync(nameof(LoginPage));
            }
            else
            {
                await Shell.Current.GoToAsync(nameof(ManageBudgetPage));
            }
        }
    }
}