using OnTrack_Budgeting.FirebaseApi.Isync;
using OnTrack_Budgeting.FirebaseApi.JsonToC_mappers;
using OnTrack_Budgeting.Models;
using System.Text.Json;

namespace OnTrack_Budgeting.FirebaseApi.Sync
{
    public sealed class FirebaseLoginCoordinator
    {
        private readonly IFirebaseAuthService _firebaseAuthService;
        private readonly SyncService _syncService;

        public FirebaseLoginCoordinator(IFirebaseAuthService firebaseAuthService, SyncService syncService)
        {
            _firebaseAuthService = firebaseAuthService;
            _syncService = syncService;
        }

        public async Task LoginAndSyncAsync(string email, string password)
        {
            var session = await _firebaseAuthService.SignInAsync(email, password);
            await _syncService.RunPushSyncAsync(session.LocalId);
        }

    }
}
    