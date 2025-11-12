using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace MunicipalServicesMvc.Models
{
    public static class ValidationHelpers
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

        /// <summary>
        /// Normalises a free-text Location: trim, remove control chars, collapse whitespace, limit length.
        /// Returns empty string if input is null/whitespace.
        /// </summary>
        public static string NormalizeLocation(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            s = s.Trim();
            // remove repeated whitespace
            s = Regex.Replace(s, @"\s+", " ");
            // strip control characters
            s = new string(Array.FindAll(s.ToCharArray(), c => !char.IsControl(c)));
            // limit length
            if (s.Length > 200) s = s.Substring(0, 200);
            return s;
        }
    }
}
