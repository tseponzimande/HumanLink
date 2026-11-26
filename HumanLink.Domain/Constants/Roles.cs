namespace HumanLink.Domain.Constants
{
    public static class Roles
    {
        public const string User = "User";
        public const string Moderator = "Moderator";
        public const string Admin = "Admin";
        public const string AdminOrModerator = Admin + "," + Moderator;
        public static readonly string[] All = [User, Moderator, Admin];
    }
}