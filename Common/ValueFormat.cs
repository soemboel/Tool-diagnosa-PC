using System;
using System.Globalization;

namespace ToolDiagnosaPC.Common
{
    public static class ValueFormat
    {
        public const string Unknown = "Tidak tersedia";

        private static readonly string[] Units = { "B", "KB", "MB", "GB", "TB", "PB" };

        public static string Text(string value, string fallback = Unknown)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        public static bool IsKnown(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value != Unknown;
        }

        public static string Bytes(ulong bytes)
        {
            if (bytes == 0)
            {
                return "0 B";
            }

            var order = 0;
            var size = (double)bytes;

            while (size >= 1024 && order < Units.Length - 1)
            {
                size /= 1024;
                order++;
            }

            var format = order >= 3 && size < 100 ? "0.0" : "0";
            return size.ToString(format, CultureInfo.CurrentCulture) + " " + Units[order];
        }

        public static string Speed(long bitsPerSecond)
        {
            if (bitsPerSecond <= 0)
            {
                return Unknown;
            }

            if (bitsPerSecond >= 1000000000)
            {
                return (bitsPerSecond / 1000000000d).ToString("0.0", CultureInfo.CurrentCulture) + " Gbps";
            }

            return (bitsPerSecond / 1000000d).ToString("0", CultureInfo.CurrentCulture) + " Mbps";
        }

        public static string Mhz(int megahertz)
        {
            if (megahertz <= 0)
            {
                return Unknown;
            }

            if (megahertz >= 1000)
            {
                return (megahertz / 1000d).ToString("0.0", CultureInfo.CurrentCulture) + " GHz";
            }

            return megahertz.ToString(CultureInfo.CurrentCulture) + " MHz";
        }

        public static string Percent(double value)
        {
            return Math.Round(Math.Max(0, Math.Min(100, value))).ToString("0", CultureInfo.CurrentCulture) + "%";
        }

        public static string Date(DateTime? value)
        {
            return value.HasValue
                ? value.Value.ToString("dd MMM yyyy, HH:mm", CultureInfo.CurrentCulture)
                : Unknown;
        }

        public static string ShortDate(DateTime? value)
        {
            return value.HasValue
                ? value.Value.ToString("dd MMM yyyy", CultureInfo.CurrentCulture)
                : Unknown;
        }

        public static string Duration(TimeSpan value)
        {
            if (value.TotalMinutes < 1)
            {
                return "Baru saja";
            }

            if (value.TotalDays >= 1)
            {
                return string.Format(
                    CultureInfo.CurrentCulture,
                    "{0} hari {1} jam",
                    (int)value.TotalDays,
                    value.Hours);
            }

            if (value.TotalHours >= 1)
            {
                return string.Format(
                    CultureInfo.CurrentCulture,
                    "{0} jam {1} menit",
                    (int)value.TotalHours,
                    value.Minutes);
            }

            return string.Format(CultureInfo.CurrentCulture, "{0} menit", Math.Max(1, (int)value.TotalMinutes));
        }

        public static string Compact(string value, int maximumLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Unknown;
            }

            var clean = value.Replace("\r", " ").Replace("\n", " ").Trim();
            while (clean.Contains("  "))
            {
                clean = clean.Replace("  ", " ");
            }

            return clean.Length <= maximumLength
                ? clean
                : clean.Substring(0, Math.Max(0, maximumLength - 1)).TrimEnd() + "…";
        }
    }
}
