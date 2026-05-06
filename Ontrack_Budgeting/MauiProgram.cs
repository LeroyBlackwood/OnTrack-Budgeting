using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Views;
using Microsoft.Extensions.Logging;
using OnTrack_Budgeting;
using OnTrack_Budgeting.FirebaseApi.FirebaseModels;
using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.FirebaseApi.JsonToC_mappers;
using OnTrack_Budgeting.FirebaseApi.Sync;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using OnTrack_Budgeting.Services;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.SqliteSerivce;
using OnTrack_Budgeting.ViewModels;
using OnTrack_Budgeting.ViewModels.BudgetVMs;
using OnTrack_Budgeting.ViewModels.UserVMs;
using OnTrack_Budgeting.Views;
using OnTrack_Budgeting.Views.BudgetViews;
using OnTrack_Budgeting.Views.IncomeViews;

namespace Ontrack_Budgeting
{
    public static class MauiProgram
    {

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Firebase project configuration
            var firebaseOptions = new FirebaseOptions
            {
                ApiKey = "AIzaSyBB6aml69LD0SMooSkKrx_9F897n2tPMEU",
                ProjectId = "ontrackbudgetingsystem",
                FirestoreDatabase = "(default)"
            };

            // ============================================================
            // CORE APP SERVICES
            // ============================================================

            builder.Services.AddSingleton(firebaseOptions);
            builder.Services.AddSingleton(new HttpClient());

            builder.Services.AddSingleton<ISqliteCon, SqliteCon>();
            builder.Services.AddSingleton<IDbInitializer, DbInitializer>();
            builder.Services.AddSingleton<SessionUser>();

            // If your SqliteCon exposes SQLiteAsyncConnection as Database,
            // this allows repositories to receive the database connection.
            builder.Services.AddSingleton(sp =>
                sp.GetRequiredService<ISqliteCon>().Database
            );

            // ============================================================
            // DOMAIN SERVICES
            // ============================================================

            builder.Services.AddTransient<IService<Income>, IncomeService>();
            builder.Services.AddTransient<IService<Category>, CategoryService>();
            builder.Services.AddTransient<IService<IncomeSource_>, IncomeSourceService>();
            builder.Services.AddTransient<IService<Expense>, ExpenseService>();
            builder.Services.AddTransient<IService<BudgetingPeriod>, BudgetPeriodService>();
            builder.Services.AddTransient<IService<CategoryBudget>, BudgetedAmtService>();

            builder.Services.AddTransient<IIncomeService, IncomeService>();
            builder.Services.AddTransient<IExpenseService, ExpenseService>();
            builder.Services.AddTransient<IBudgetedAmtService, BudgetedAmtService>();
            builder.Services.AddTransient<ILoginService, LoginService>();
            builder.Services.AddTransient<SetDirtyToTrue>();

            // ============================================================
            // HELPERS
            // ============================================================

            builder.Services.AddTransient<Popup>();
            builder.Services.AddTransient<Loader>();

            // ============================================================
            // FIREBASE SERVICES
            // ============================================================

            builder.Services.AddSingleton<IFirebaseAuthService, FirebaseAuthService>();
            builder.Services.AddSingleton<IFirestoreRestService, FirestoreRestService>();

            // ============================================================
            // FIRESTORE JSON MAPPERS
            // ============================================================

            builder.Services.AddSingleton<IFirestoreEntityMapper<User>, UserMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<Address>, AddressMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<State>, StateMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<Country>, CountryMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<Login>, LoginMapper>();

            builder.Services.AddSingleton<IFirestoreEntityMapper<Income>, IncomeMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<IncomeSource_>, IncomeSourceMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<Category>, CategoryMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<BudgetingPeriod>, BudgetingPeriodMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<CategoryBudget>, CategoryBudgetMapper>();
            builder.Services.AddSingleton<IFirestoreEntityMapper<Expense>, ExpenseMapper>();


            // ============================================================
            // SYNC REPOSITORY + SYNC SERVICES
            // ============================================================

            /*
             * IMPORTANT:
             * Do not register GenericPullSyncService<User>,
             * GenericPullSyncService<Expense>, etc. one by one.
             *
             * This open-generic registration automatically supports:
             * GenericPullSyncService<User>
             * GenericPullSyncService<Expense>
             * GenericPullSyncService<Category>
             * etc.
             */

            builder.Services.AddScoped(typeof(ISyncableRepository<>), typeof(SqliteSyncableRepository<>));

            builder.Services.AddScoped(typeof(GenericSyncService<>));

            /*
             * Coordinator services.
             * Use Scoped if they depend directly on GenericSyncService<T>,
             * GenericPullSyncService<T>, or ISyncableRepository<T>.
             */
            builder.Services.AddScoped<SyncService>();
            builder.Services.AddScoped<SyncAllService>();

            // ============================================================
            // VIEWMODELS
            // ============================================================

            builder.Services.AddTransient<LoginVM>();
            builder.Services.AddTransient<RegistrationVM>();
            builder.Services.AddTransient<ManageBudgetViewModel>();
            builder.Services.AddTransient<ViewIncomeVM>();
            builder.Services.AddTransient<ViewExpenseVM>();
            builder.Services.AddTransient<ManageBudgetingPeriodVm>();
            builder.Services.AddTransient<BufferVm>();

            // ============================================================
            // PAGES
            // ============================================================

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegistrationForm>();
            builder.Services.AddTransient<ManageBudgetPage>();
            builder.Services.AddTransient<ViewIncome>();
            builder.Services.AddTransient<ViewExpense>();
            builder.Services.AddTransient<ManageBudgetingPeriod>();
            builder.Services.AddTransient<BufferPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

    }
}
