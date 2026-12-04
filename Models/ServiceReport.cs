using System.Collections.ObjectModel;
using System.Linq;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Models
{
    public sealed class ServiceReport
    {
        public ObservableCollection<ServiceInfo> Services { get; } = new ObservableCollection<ServiceInfo>();

        public int TotalCount => Services.Count;

        public int RunningCount => Services.Count(service => service.IsRunning);

        public int StoppedCount => Services.Count(service => !service.IsRunning);

        public int AutomaticCount => Services.Count(service => service.IsAutomatic);

        public int DelayedCount => Services.Count(service => service.IsDelayedAutomatic);

        public string TotalText => TotalCount.ToString();

        public string RunningText => RunningCount.ToString();

        public string StoppedText => StoppedCount.ToString();

        public string AutomaticText => AutomaticCount.ToString();

        public string SummaryText => string.Format(
            "{0} layanan terdaftar • {1} berjalan • {2} otomatis",
            TotalCount,
            RunningCount,
            AutomaticCount);
    }

    public sealed class ServiceInfo
    {
        public string Name { get; set; } = ValueFormat.Unknown;

        public string DisplayName { get; set; } = ValueFormat.Unknown;

        public string Description { get; set; } = "Tidak ada deskripsi.";

        public string Status { get; set; } = ValueFormat.Unknown;

        public string StartType { get; set; } = ValueFormat.Unknown;

        public bool IsRunning { get; set; }

        public bool CanStop { get; set; }

        public bool IsAutomatic { get; set; }

        public bool IsDelayedAutomatic { get; set; }

        public string StatusText => IsRunning ? "Berjalan" : "Berhenti";

        public string Tone => IsRunning ? Common.Tone.Good : Common.Tone.Neutral;

        public string StartTypeText
        {
            get
            {
                if (StartType == "Automatic")
                {
                    return IsDelayedAutomatic ? "Otomatis (delayed)" : "Otomatis";
                }

                if (StartType == "Manual")
                {
                    return "Manual";
                }

                if (StartType == "Disabled")
                {
                    return "Nonaktif";
                }

                return StartType;
            }
        }

        public string CanStopText => CanStop ? "Ya" : "Tidak";

        public string ToolTipText => string.Format("{0}\n{1}\nStatus: {2} • {3}", DisplayName, Description, Status, StartTypeText);

        public bool Matches(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return true;
            }

            var value = query.Trim();
            return DisplayName.IndexOf(value, System.StringComparison.OrdinalIgnoreCase) >= 0
                || Name.IndexOf(value, System.StringComparison.OrdinalIgnoreCase) >= 0
                || Description.IndexOf(value, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
