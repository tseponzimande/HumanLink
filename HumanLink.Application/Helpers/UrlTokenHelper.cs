namespace HumanLink.Application.Helpers
{
    public static class UrlTokenHelper
    {
        public static string Encode(string token)
        {
            return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(token));
        }

        public static string? Decode(string encodedToken)
        {
            try
            {
                return Encoding.UTF8.GetString(Base64Url.DecodeFromChars(encodedToken));
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}
