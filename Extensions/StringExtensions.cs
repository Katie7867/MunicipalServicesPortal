namespace MunicipalServicesMvc.Extensions
{
    public static class StringExtensions
    {
        public static string Truncate(this string src, int len)
        {
            if (string.IsNullOrEmpty(src)) return src ?? string.Empty;
            if (src.Length <= len) return src;
            return src.Substring(0, len).TrimEnd() + "...";
        }
    }
}
