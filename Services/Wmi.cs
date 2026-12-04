using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Services
{
    internal static class Wmi
    {
        public static IEnumerable<ManagementObject> Query(string query, string scope = null)
        {
            using (var searcher = scope == null
                ? new ManagementObjectSearcher(query)
                : new ManagementObjectSearcher(scope, query))
            using (var results = searcher.Get())
            {
                foreach (ManagementObject item in results)
                {
                    using (item)
                    {
                        yield return item;
                    }
                }
            }
        }

        public static string Text(ManagementBaseObject item, string property)
        {
            if (item == null)
            {
                return ValueFormat.Unknown;
            }

            try
            {
                var value = item[property];
                if (value == null)
                {
                    return ValueFormat.Unknown;
                }

                var text = Convert.ToString(value, CultureInfo.CurrentCulture);
                return string.IsNullOrWhiteSpace(text) ? ValueFormat.Unknown : text.Trim();
            }
            catch
            {
                return ValueFormat.Unknown;
            }
        }

        public static ulong Number(ManagementBaseObject item, string property)
        {
            if (item == null)
            {
                return 0;
            }

            try
            {
                var value = item[property];
                if (value == null)
                {
                    return 0;
                }

                return Convert.ToUInt64(value, CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0;
            }
        }

        public static int Integer(ManagementBaseObject item, string property)
        {
            var value = Number(item, property);
            return value > int.MaxValue ? int.MaxValue : (int)value;
        }

        public static bool Flag(ManagementBaseObject item, string property)
        {
            if (item == null)
            {
                return false;
            }

            try
            {
                var value = item[property];
                return value != null && Convert.ToBoolean(value, CultureInfo.InvariantCulture);
            }
            catch
            {
                return false;
            }
        }

        public static DateTime? Date(ManagementBaseObject item, string property)
        {
            if (item == null)
            {
                return null;
            }

            try
            {
                var value = item[property];
                if (value == null)
                {
                    return null;
                }

                return ManagementDateTimeConverter.ToDateTime(value.ToString());
            }
            catch
            {
                return null;
            }
        }

        public static int[] Numbers(ManagementBaseObject item, string property)
        {
            if (item == null)
            {
                return new int[0];
            }

            try
            {
                var value = item[property] as Array;
                if (value == null)
                {
                    return new int[0];
                }

                var numbers = new List<int>();
                foreach (var entry in value)
                {
                    try
                    {
                        numbers.Add(Convert.ToInt32(entry, CultureInfo.InvariantCulture));
                    }
                    catch
                    {
                    }
                }

                return numbers.ToArray();
            }
            catch
            {
                return new int[0];
            }
        }
    }
}
