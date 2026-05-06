namespace OnTrack_Budgeting.SessionHandler
{
    public class SessionUser()
    {
        public string Id { get; private set; } = string.Empty;
        public string UName { get; private set; } = string.Empty;
        public string firebaseId { get; private set; } = string.Empty;
        public string FbPendingEmail { get; private set; } = string.Empty;
        public string FbPendingPassword { get; private set; } = string.Empty;

        public void GetUserSignIn(string id = "", string uName = "", string firebaseId = "")
        {
            this.Id = id;
            this.UName = uName;
            this.firebaseId = firebaseId;
        }

        public void PendingFirebaseRegistration(string email, string password)
        {
            FbPendingEmail = email;
            FbPendingPassword = password;
        }


        public void Logout()
        {
            Id = UName = "";

        }

    };
  

    
}
