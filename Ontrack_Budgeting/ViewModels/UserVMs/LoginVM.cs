using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.FirebaseApi.FirebaseModels;
using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.IServices;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.SqliteSerivce;
using OnTrack_Budgeting.Views;

namespace OnTrack_Budgeting.ViewModels.UserVMs
{
    public partial class LoginVM : BaseVM
    {
        private readonly ILoginService _login;
        private readonly SessionUser _su;
        private readonly IFirebaseAuthService _firebaseAuthService;
        private readonly SyncAllService _syncAllService;
        private readonly SetDirtyToTrue _setDirtyToTrue;
        private readonly ISqliteCon _userService;

        public LoginVM(
            ILoginService login,
            SessionUser su,
            IFirebaseAuthService firebaseAuthService,
            SetDirtyToTrue setDirtyToTrue,
            SyncAllService syncAllService,
            ISqliteCon userService)
        {
            _login = login;
            _su = su;
            _firebaseAuthService = firebaseAuthService;
            _syncAllService = syncAllService;
            _setDirtyToTrue = setDirtyToTrue;
            _userService = userService;

            LoginImage = "login.png";
            ShowPassword = "showpassword.jpg";
            ShowNewPassword = "showpassword.jpg";
            ShowConfirmNewPassword = "showpassword.jpg";

            Title = "Login";
            IsLoggingIn = true;
        }

        [ObservableProperty] private bool isLoggingIn = true;
        public bool IsForgotPassword => !IsLoggingIn;

        [ObservableProperty] private string userEmail = string.Empty;
        [ObservableProperty] private string password = string.Empty;

        [ObservableProperty] private string loginImage = string.Empty;
        [ObservableProperty] private string showPassword = string.Empty;
        [ObservableProperty] private bool isPassword = true;

        [ObservableProperty] private bool rememberMe;

        [ObservableProperty] private bool isShowNewPassword = true;
        [ObservableProperty] private bool isShowConfirmNewPassword = true;

        [ObservableProperty] private string showNewPassword = string.Empty;
        [ObservableProperty] private string showConfirmNewPassword = string.Empty;

        [ObservableProperty] private string forgotPasswordEmail = string.Empty;
        [ObservableProperty] private string newPassword = string.Empty;
        [ObservableProperty] private string confirmNewPassword = string.Empty;

        // ================= LOGIN =================
        [RelayCommand]
        private async Task LoginAsync()
        {
            if (!ValidateLoginInput())
                return;

            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var user = await GetLocalOrRestoreUserAsync();

                if (user == null)
                    return;

                await Shell.Current.GoToAsync(nameof(ManageBudgetPage));
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error", $"Something went wrong.\n{ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool ValidateLoginInput()
        {
            if (!string.IsNullOrWhiteSpace(UserEmail) &&
                !string.IsNullOrWhiteSpace(Password))
                return true;

            _ = ShowAlertAsync("Error", "Please enter both email and password.");
            return false;
        }

        // ================= CORE LOGIN LOGIC =================
        private async Task<User?> GetLocalOrRestoreUserAsync()
        {
            string firebaseId = string.Empty;
            FirebaseAuthSession? firebaseAuth = null;

            string email = UserEmail.Trim();

            // STEP 1: Try LOCAL login first
            var user = await _login.LoginAsync(email, Password);

            // STEP 2: Try Firebase login (only if internet)
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                try
                {
                    firebaseAuth = await _firebaseAuthService.SignInAsync(email, Password);

                    if (firebaseAuth != null && !string.IsNullOrWhiteSpace(firebaseAuth.LocalId))
                        firebaseId = firebaseAuth.LocalId;
                }
                catch
                {
                    firebaseAuth = null;
                    firebaseId = string.Empty;
                }
            }

            // ================= CASE 1: USER NOT LOCAL =================
            if (user == null)
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await ShowAlertAsync("Error", "No internet and user not found locally.");
                    return null;
                }

                if (string.IsNullOrWhiteSpace(firebaseId))
                {
                    await ShowAlertAsync("Error", "Invalid credentials.");
                    return null;
                }

                // 🔥 Pull data FIRST (safe)
                await new HasInternet().TryPullAsync(firebaseId, _syncAllService);

                user = await _login.GetUserByEmail(email);

                if (user == null)
                {
                    await ShowAlertAsync("Error", "User could not be restored.");
                    return null;
                }

                // Update local password
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password);
                user.IsDirty = false;
                user.UpdatedAtUtc = DateTime.UtcNow;

                await _userService.Database.UpdateAsync(user);
            }
            else
            {
                // ================= CASE 2: LOCAL USER EXISTS =================

                // If Firebase account does not exist → register it
                if (string.IsNullOrWhiteSpace(firebaseId) &&
                    Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                {
                    try
                    {
                        await _setDirtyToTrue.SetAllTableDirtyToTrue();

                        await new HasInternet().TryRegisterFirebaseAsync(
                            _su,
                            email,
                            Password,
                            _firebaseAuthService);

                        firebaseAuth = await _firebaseAuthService.SignInAsync(email, Password);

                        if (firebaseAuth != null && !string.IsNullOrWhiteSpace(firebaseAuth.LocalId))
                        {
                            firebaseId = firebaseAuth.LocalId;

                            // 🔥 Push ONLY after successful registration
                            await new HasInternet().TryPushAsync(firebaseId, _syncAllService);
                        }
                    }
                    catch
                    {
                        // Don't crash login if Firebase fails
                        firebaseId = string.Empty;
                    }
                }
            }

            // ================= FINAL SYNC =================
            // Only pull if Firebase ID exists
            if (!string.IsNullOrWhiteSpace(firebaseId))
            {
                try
                {
                    await new HasInternet().TryPullAsync(firebaseId, _syncAllService);
                }
                catch
                {
                    // Ignore sync failure → login still succeeds
                }
            }

            // Set session AFTER everything is stable
            _su.GetUserSignIn(user.Id, user.Username, firebaseId);

            return user;
        }

        // ================= RESET PASSWORD =================
        [RelayCommand]
        private async Task ResetForgotPassword()
        {
            if (string.IsNullOrWhiteSpace(ForgotPasswordEmail))
            {
                await ShowAlertAsync("Error", "Enter email.");
                return;
            }

            if (IsBusy) return;

            try
            {
                IsBusy = true;

                await _firebaseAuthService.SendPasswordResetEmailAsync(ForgotPasswordEmail.Trim());

                await CancelForgotPassword();
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ================= UI COMMANDS =================
        [RelayCommand]
        private async Task NavigateToRegister()
        {
            await Shell.Current.GoToAsync(nameof(RegistrationForm));
        }

        [RelayCommand]
        private void TogglePassword()
        {
            IsPassword = !IsPassword;
        }

        [RelayCommand]
        private void ToggleNewPassword()
        {
            IsShowNewPassword = !IsShowNewPassword;
        }

        [RelayCommand]
        private void ToggleShowConfirmNewPassword()
        {
            IsShowConfirmNewPassword = !IsShowConfirmNewPassword;
        }

        [RelayCommand]
        private void NavToForgotPassword()
        {
            IsLoggingIn = false;
        }

        [RelayCommand]
        private Task CancelForgotPassword()
        {
            IsLoggingIn = true;

            ForgotPasswordEmail = string.Empty;
            NewPassword = string.Empty;
            ConfirmNewPassword = string.Empty;

            return Task.CompletedTask;
        }

        private static Task ShowAlertAsync(string title, string message)
        {
            return Shell.Current.DisplayAlertAsync(title, message, "Ok");
        }

        // ================= UI STATE =================
        partial void OnIsPasswordChanged(bool value)
        {
            ShowPassword = value ? "showpassword.jpg" : "hidepassword.jpg";
        }

        partial void OnIsShowNewPasswordChanged(bool value)
        {
            ShowNewPassword = value ? "showpassword.jpg" : "hidepassword.jpg";
        }

        partial void OnIsShowConfirmNewPasswordChanged(bool value)
        {
            ShowConfirmNewPassword = value ? "showpassword.jpg" : "hidepassword.jpg";
        }

        partial void OnIsLoggingInChanged(bool value)
        {
            Title = value ? "Login" : "Forgot Password";
            OnPropertyChanged(nameof(IsForgotPassword));
        }
    }
}