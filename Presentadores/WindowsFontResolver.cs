using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using PdfSharp.Fonts;

namespace TaxisSMG.Presentadores
{
    public class WindowsFontResolver : IFontResolver
    {
        private static readonly Dictionary<string, string> FontFileCache = new(StringComparer.OrdinalIgnoreCase);
        private static bool _cacheLoaded;
        private static readonly string FontDir;

        static WindowsFontResolver()
        {
            FontDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "..", "Fonts");
        }

        private static void EnsureCacheLoaded()
        {
            if (_cacheLoaded) return;
            _cacheLoaded = true;

            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts");
            if (key == null) return;

            foreach (var fontEntry in key.GetValueNames())
            {
                var fileName = key.GetValue(fontEntry)?.ToString();
                if (string.IsNullOrEmpty(fileName)) continue;

                var fontPath = Path.Combine(FontDir, fileName);
                if (File.Exists(fontPath))
                {
                    FontFileCache[fontEntry] = fontPath;
                }
            }
        }

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            EnsureCacheLoaded();

            var boldSuffix = isBold ? " Bold" : "";
            var italicSuffix = isItalic ? " Italic" : "";

            var styleSuffix = (isBold, isItalic) switch
            {
                (true, true) => " Bold Italic",
                (true, false) => " Bold",
                (false, true) => " Italic",
                (false, false) => " Regular"
            };

            var variations = new[]
            {
                familyName + styleSuffix,
                familyName + boldSuffix + italicSuffix,
                familyName + " Bold",
                familyName + " Italic",
                familyName + " Regular",
                familyName
            };

            foreach (var variation in variations)
            {
                if (FontFileCache.TryGetValue(variation, out _))
                {
                    return new FontResolverInfo(variation, false, false);
                }
            }

            foreach (var kvp in FontFileCache)
            {
                if (kvp.Key.StartsWith(familyName, StringComparison.OrdinalIgnoreCase))
                {
                    return new FontResolverInfo(kvp.Key, false, false);
                }
            }

            return null;
        }

        public byte[] GetFont(string faceName)
        {
            EnsureCacheLoaded();

            if (FontFileCache.TryGetValue(faceName, out var fontPath))
            {
                return File.ReadAllBytes(fontPath);
            }

            var filePath = Path.Combine(FontDir, faceName + ".ttf");
            if (File.Exists(filePath)) return File.ReadAllBytes(filePath);

            filePath = Path.Combine(FontDir, faceName + ".otf");
            if (File.Exists(filePath)) return File.ReadAllBytes(filePath);

            throw new InvalidOperationException($"Font '{faceName}' not found.");
        }
    }
}
