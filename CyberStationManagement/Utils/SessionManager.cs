namespace CyberStationManagement.Utils
{
    public static class SessionManager
    {
        public static Models.User CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Role == "Admin";
        public static bool IsStaff => CurrentUser?.Role == "Staff" || IsAdmin;
        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout() => CurrentUser = null;
    }
}