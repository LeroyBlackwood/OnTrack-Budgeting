using OnTrack_Budgeting.FirebaseApi.FirebaseModels;
using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.FirebaseApi.Sync;
using OnTrack_Budgeting.Helper.SyncAllHelperService;
using OnTrack_Budgeting.SessionHandler;

namespace OnTrack_Budgeting.Helper
{
    public class HasInternet
    {
        // This method checks for internet connectivity and attempts to push all local changes to Firebase if connected
        // If not connected, it simply returns without doing anything.
        public async Task TryPushAsync(string firebaseUid, SyncAllService _syncAllService)
        {
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                try
                {
                    await _syncAllService.PushAllAsync(firebaseUid);
                }
                catch (Exception ex)
                {
                    // Log it or notify user (optional)
                    System.Diagnostics.Debug.WriteLine($"Sync failed: {ex.Message}");
                }
            }
        }
        // This method checks for internet connectivity and attempts to pull all remote
        // changes from Firebase if connected
        public async Task TryPullAsync(string firebaseUid, SyncAllService _syncAllService)
        {
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                try
                {
                    await _syncAllService.PullAllAsync(firebaseUid);
                }
                catch (Exception ex)
                {
                    // Log it or notify user (optional)
                    System.Diagnostics.Debug.WriteLine($"Sync failed: {ex.Message}");
                }
            }
        }

        // This method attempts to register a Firebase account for the user. If there is no internet connection, it saves the pending registration details
        // and informs the user that the account will be created when they reconnect.
        public async Task TryRegisterFirebaseAsync(
            SessionUser sessionUser,
            string email,
            string password,
            IFirebaseAuthService firebaseAuthService)
        {
            sessionUser.PendingFirebaseRegistration(email, password);

            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                sessionUser.PendingFirebaseRegistration(email, password);

                await Shell.Current.DisplayAlertAsync(
                    "Offline",
                    "No internet connection. Firebase account will be created when you reconnect.",
                    "OK");

                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(sessionUser.FbPendingEmail))
                    return;
                FirebaseAuthSession? firebaseResult =
                    await firebaseAuthService.SignUpAsync(email.Trim(), password);

                if (firebaseResult == null)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error",
                        "Firebase registration failed.",
                        "OK");

                    return;
                }

                // Clear pending registration after success
                sessionUser.PendingFirebaseRegistration("", "");

            }
            catch (Exception ex)
            {
                // Keep pending if online attempt failed
                sessionUser.PendingFirebaseRegistration(email, password);

                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    $"Firebase registration failed.\n\n{ex.Message}",
                    "OK");
            }
        }
    }
}