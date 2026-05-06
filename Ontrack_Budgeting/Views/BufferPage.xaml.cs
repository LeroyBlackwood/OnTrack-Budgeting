using OnTrack_Budgeting.ViewModels;

namespace OnTrack_Budgeting.Views;

public partial class BufferPage : ContentPage
{
    public BufferPage(BufferVm vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is BufferVm vm)
        {
            await vm.RouterCommand.ExecuteAsync(null);
        }
    }
}