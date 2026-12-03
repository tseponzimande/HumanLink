namespace HumanLink.Domain.Constants
{
    public static class FileRules
    {
        public const int MaxImageSizeBytes = 2 * 1024 * 1024; 
        public const int MaxCasePhotoSizeBytes = 5 * 1024 * 1024;
        public const int MaxCasePhotoRequestBytes = MaxCasePhotoSizeBytes + 1024 * 1024;
    }

    public static class UploadFolders
    {
        public const string Avatars = "avatars";
        public const string CasePhotos = "case-photos";
    }
}
