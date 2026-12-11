using System;
using System.Globalization;

namespace Szakdolgozat_Implementacio_BozsikArmandViktor
{
    /// <summary>
    /// Chooses the user interface language: "hu" (Hungarian, the original texts) or "en" (English).
    /// Order: command-line switch (--lang en|hu or --lang=en|hu), then the UiLanguage
    /// setting in App.config, then the Windows display language (Hungarian if it is
    /// Hungarian, English otherwise).
    /// </summary>
    public static class UiLanguage
    {
        public const string Hungarian = "hu";
        public const string English = "en";

        public static string Resolve(string[] args, string configured, CultureInfo system)
        {
            string fromArgs = FromArgs(args);
            if (fromArgs != null)
            {
                return fromArgs;
            }

            string fromConfig = Normalise(configured);
            if (fromConfig != null)
            {
                return fromConfig;
            }

            if (system != null && system.TwoLetterISOLanguageName == Hungarian)
            {
                return Hungarian;
            }
            return English;
        }

        private static string FromArgs(string[] args)
        {
            if (args == null)
            {
                return null;
            }
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (arg.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase))
                {
                    return Normalise(arg.Substring("--lang=".Length));
                }
                if (string.Equals(arg, "--lang", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    return Normalise(args[i + 1]);
                }
            }
            return null;
        }

        private static string Normalise(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            string v = value.Trim().ToLowerInvariant();
            if (v == Hungarian || v.StartsWith("hu-"))
            {
                return Hungarian;
            }
            if (v == English || v.StartsWith("en-"))
            {
                return English;
            }
            return null;
        }
    }
}
