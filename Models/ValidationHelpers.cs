namespace MunicipalServicesMvc.Models
{
    public  static class ValidationHelpers
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",".jpeg",".png",".pdf"
        };

        public static bool IsSafeFileName(string fileName)
        {
            var ext = Path.GetExtension(fileName);
            return !string.IsNullOrWhiteSpace(ext) && AllowedExtensions.Contains(ext);
        }
    }
}
