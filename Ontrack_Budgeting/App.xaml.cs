using Ontrack_Budgeting;
using OnTrack_Budgeting.IServices;

namespace OnTrack_Budgeting
{
    public partial class App : Application
    {
        public App(IDbInitializer dbInitializer)
        {
            InitializeComponent();

            _ = Task.Run(async () =>
            {
                try
                {
                    await dbInitializer.InitializeAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"\n\n\n\n\n\n\nDatabase initialization failed: {ex.Message}");
                }
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}