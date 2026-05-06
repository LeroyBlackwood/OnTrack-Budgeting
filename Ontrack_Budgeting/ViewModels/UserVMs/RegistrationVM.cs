using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OnTrack_Budgeting.FirebaseApi.FirebaseModels;
using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.FirebaseApi.Sync;
using OnTrack_Budgeting.Helper;
using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.ReadImageModel;
using OnTrack_Budgeting.SessionHandler;
using OnTrack_Budgeting.SqliteSerivce;
using OnTrack_Budgeting.Views;
using System.Collections.ObjectModel;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace OnTrack_Budgeting.ViewModels
{
    public partial class RegistrationVM : BaseVM
    {
        private string defaultImage = "defaultimage.jpg";

        [ObservableProperty] private bool isPassword = true;
        [ObservableProperty] private bool isConfirmPassword = true;

        [ObservableProperty] private ObservableCollection<State> states = new ObservableCollection<State>();
        [ObservableProperty] private State? selectedState;

        [ObservableProperty] private ObservableCollection<Country> countries = new ObservableCollection<Country>();
        [ObservableProperty] private Country? selectedCountry;

        [ObservableProperty] private string firstName = "", password = "";
        [ObservableProperty] private string middleName = "";
        [ObservableProperty] private string lastName = "";
        [ObservableProperty] private string profilePictureUrl = "";
        [ObservableProperty] private string passwordHash = "";
        [ObservableProperty] private string confirmPassword = "";
        [ObservableProperty] private bool isActive = true;

        [ObservableProperty] private string phoneNumber = "";
        [ObservableProperty] private string email = "";
        [ObservableProperty] private string age = "";

        [ObservableProperty] private string street1 = "";
        [ObservableProperty] private string street2 = "";
        [ObservableProperty] private string city = "";
        [ObservableProperty] private string state = "";
        [ObservableProperty] private string country = "";

        private readonly ISqliteCon _db;
        private readonly SessionUser _su;

        private readonly IFirebaseAuthService _fBAuthService;
        private readonly GenericSyncService<Address> _addressSyncService;
        private readonly GenericSyncService<User> _userSyncService;

        public RegistrationVM(
            ISqliteCon db,
            SessionUser su,
            GenericSyncService<User> userSyncService,
            GenericSyncService<Address> addressSyncService,
            IFirebaseAuthService fBAuthService)
        {
            Title = "Register User";

            _db = db;
            _su = su;

            IsCreating = true;
            IsConfirmPassword = IsPassword = false;

            _userSyncService = userSyncService;
            _addressSyncService = addressSyncService;
            _fBAuthService = fBAuthService;

            ShowPassword();
            ShowConfirmPassword();

            ProfilePictureUrl = defaultImage;

            _ = LoadCountries();
        }

        private async Task LoadCountries()
        {
            try
            {
                // Use injected database service instead of creating new SqliteCon()
                var countriesList = await _db.GetListAsync<Country>();
                Countries = new ObservableCollection<Country>(countriesList);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Fail to load country:\n{ex.Message}",
                    "Ok");
            }
        }

        partial void OnSelectedCountryChanged(Country? value)
        {
            // Prevent null crash when SelectedCountry is cleared
            if (value == null)
                return;

            _ = LoadStatesForSelectedCountry(value.Id);
        }

        private async Task LoadStatesForSelectedCountry(string cId)
        {
            try
            {
                // Use injected database service instead of creating new SqliteCon()
                var statesList = await _db.GetListAsync<State>("CountryId", cId);
                States = new ObservableCollection<State>(statesList);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Fail to load states:\n{ex.Message}",
                    "Ok");
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "First name and last name are required.", "Ok");
                    return;
                }

                if (SelectedState == null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Please select a state.", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(PhoneNumber))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Phone number is required.", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Street1) || string.IsNullOrWhiteSpace(City))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Street and city are required.", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Age) || !int.TryParse(Age, out int parsedAge))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Please enter a valid age.", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Email) || !IsValidEmail(Email.Trim()))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "A valid email is required.", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password) ||
                    !Regex.IsMatch(Password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#/]).{8,}$"))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Password must be at least 8 characters and include uppercase, lowercase, number, and special character.",
                        "Ok");
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Password does not match!",
                        "Ok");
                    return;
                }

                if (IsCreating)
                {
                    var existingUsers = await _db.GetListAsync<User>(nameof(Email), Email.Trim());

                    if (existingUsers != null && existingUsers.Count > 0)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "User already exist!",
                            "Ok");
                        return;
                    }

                    var passHash = BCrypt.Net.BCrypt.HashPassword(Password);

                    var user = new User
                    {
                        PasswordHash = passHash,
                        FirstName = FirstName.Trim(),
                        MiddleName = MiddleName?.Trim() ?? "",
                        LastName = LastName.Trim(),
                        ProfilePictureUrl = ProfilePictureUrl?.Trim() ?? defaultImage,
                        IsActive = IsActive,
                        PhoneNumber = PhoneNumber.Trim(),
                        Email = Email.Trim(),
                        Age = parsedAge,

                        // Mark for sync
                        IsDirty = true,
                        IsDeleted = false,
                        UpdatedAtUtc = DateTime.UtcNow
                    };

                    var addr = new Address
                    {
                        Street1 = Street1.Trim(),
                        Street2 = Street2?.Trim() ?? "",
                        City = City.Trim(),
                        StateId = SelectedState.Id,

                        // Mark for sync
                        IsDirty = true,
                        IsDeleted = false,
                        UpdatedAtUtc = DateTime.UtcNow
                    };

                    await _db.RunInTransactionAsync(tran =>
                    {
                        tran.Insert(addr);
                        user.AddressId = addr.Id;
                        tran.Insert(user);
                    });

                    // Register Firebase only once, immediately after local registration succeeds.
                    // Do not use Connectivity.ConnectivityChanged here.
                    if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                    {
                        try
                        {
                            FirebaseAuthSession? firebaseResult =
                                await _fBAuthService.SignUpAsync(Email.Trim(), Password);

                            if (firebaseResult != null &&
                                !string.IsNullOrWhiteSpace(firebaseResult.LocalId))
                            {
                                _su.GetUserSignIn(user.Id, user.Username, firebaseResult.LocalId);

                                // Push user/address after Firebase account exists
                                await _userSyncService.PushDirtyAsync(firebaseResult.LocalId);
                                await _addressSyncService.PushDirtyAsync(firebaseResult.LocalId);
                            }
                        }
                        catch
                        {
                            // Local registration should still succeed even if Firebase fails.
                            // User can sync/register later from login flow.
                        }
                    }

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "User registered successfully.",
                        "OK");

                    await Shell.Current.GoToAsync(nameof(LoginPage));
                }
                else
                {
                    var user = await _db.Database.GetAsync<User>(_su.Id);

                    if (user == null)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "An error occurred while updating user",
                            "OK");
                        return;
                    }

                    var addr = await _db.Database.FindAsync<Address>(user.AddressId);

                    if (addr == null)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "Address record was not found.",
                            "OK");
                        return;
                    }

                    addr.Street1 = Street1.Trim();
                    addr.Street2 = Street2?.Trim() ?? "";
                    addr.City = City.Trim();
                    addr.StateId = SelectedState.Id;
                    addr.IsDirty = true;
                    addr.UpdatedAtUtc = DateTime.UtcNow;

                    var addrResult = await _db.Database.UpdateAsync(addr);

                    if (addrResult == 0)
                    {
                        await Shell.Current.DisplayAlertAsync(
                            "Error",
                            "An error occurred while updating address",
                            "OK");
                        return;
                    }

                    user.FirstName = FirstName.Trim();
                    user.MiddleName = MiddleName?.Trim() ?? "";
                    user.LastName = LastName.Trim();
                    user.Age = parsedAge;
                    user.Email = Email.Trim();
                    user.IsDirty = true;
                    user.UpdatedAtUtc = DateTime.UtcNow;
                    user.PhoneNumber = PhoneNumber.Trim();

                    await _db.Database.UpdateAsync(user);

                    if (!string.IsNullOrWhiteSpace(_su.firebaseId))
                    {
                        await _addressSyncService.PushDirtyAsync(_su.firebaseId);
                        await _userSyncService.PushDirtyAsync(_su.firebaseId);
                    }

                    await Shell.Current.DisplayAlertAsync(
                        "Success",
                        "User updated successfully.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"An error occurred while saving user.\n{ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        partial void OnPhoneNumberChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            var cleaned = new string(value.Where(c => char.IsDigit(c) || c == '+').ToArray());

            if (PhoneNumber != cleaned)
                PhoneNumber = cleaned;
        }

        [RelayCommand]
        private async Task FilePicker()
        {
            var profile = await new FileUploader().SelectSingleImageAsync("ProfilePhoto");

            if (profile != null)
                ProfilePictureUrl = profile ?? defaultImage;
        }

        [RelayCommand]
        private void ShowPassword()
        {
            IsPassword = !IsPassword;
            ShowPasswordImage = IsPassword ? "showpassword.jpg" : "hidepassword.jpg";
        }

        [RelayCommand]
        private void ShowConfirmPassword()
        {
            IsConfirmPassword = !IsConfirmPassword;
            ShowConfirmPasswordImage = IsConfirmPassword ? "showpassword.jpg" : "hidepassword.jpg";
        }

        [RelayCommand]
        private async Task GoToLogin()
        {
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }
    }
}