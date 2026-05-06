using OnTrack_Budgeting.ViewModels;
using OnTrack_Budgeting.ViewModels.BudgetVMs;
using OnTrack_Budgeting.Views;
using OnTrack_Budgeting.Views.BudgetViews;
using OnTrack_Budgeting.Views.IncomeViews;

namespace OnTrack_Budgeting
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute(nameof(RegistrationForm), typeof(RegistrationForm));
            Routing.RegisterRoute(nameof(ManageBudgetPage), typeof(ManageBudgetPage));
            Routing.RegisterRoute(nameof(ViewIncome), typeof(ViewIncome));
            Routing.RegisterRoute(nameof(ViewExpense), typeof(ViewExpense));
            Routing.RegisterRoute(nameof(ManageBudgetingPeriod), typeof(ManageBudgetingPeriod));
            //Routing.RegisterRoute(nameof(BufferPage), typeof(BufferPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));


        }
    }
}
