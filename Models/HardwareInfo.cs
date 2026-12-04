using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Models
{
    public sealed class HardwareInfo
    {
        public string ComputerName { get; set; } = Environment.MachineName;

        public string Manufacturer { get; set; } = ValueFormat.Unknown;

        public string Model { get; set; } = ValueFormat.Unknown;

        public string SerialNumber { get; set; } = ValueFormat.Unknown;

        public string Domain { get; set; } = ValueFormat.Unknown;

        public string ChassisType { get; set; } = ValueFormat.Unknown;

        public bool IsLaptop { get; set; }

        public CpuInfo Cpu { get; set; } = new CpuInfo();

        public MemoryInfo Memory { get; set; } = new MemoryInfo();

        public OsInfo Os { get; set; } = new OsInfo();

        public BoardInfo Board { get; set; } = new BoardInfo();

        public BiosInfo Bios { get; set; } = new BiosInfo();

        public BatteryInfo Battery { get; set; } = new BatteryInfo();

        public ObservableCollection<GpuInfo> Graphics { get; } = new ObservableCollection<GpuInfo>();

        public ObservableCollection<string> Warnings { get; } = new ObservableCollection<string>();

        public bool HasGraphics => Graphics.Count > 0;

        public string DeviceTitle
        {
            get
            {
                var manufacturer = ValueFormat.IsKnown(Manufacturer) ? Manufacturer.Trim() : string.Empty;
                var model = ValueFormat.IsKnown(Model) ? Model.Trim() : string.Empty;

                if (string.IsNullOrEmpty(model))
                {
                    return ValueFormat.Text(manufacturer, "PC Tanpa Nama");
                }

                if (!string.IsNullOrEmpty(manufacturer) &&
                    model.StartsWith(manufacturer, StringComparison.OrdinalIgnoreCase))
                {
                    return model;
                }

                return string.Join(" ", new[] { manufacturer, model }.Where(part => !string.IsNullOrEmpty(part)));
            }
        }

        public string DeviceTypeText => IsLaptop ? "Laptop" : "Desktop";
    }

    public sealed class CpuInfo
    {
        public string Name { get; set; } = ValueFormat.Unknown;

        public int Cores { get; set; }

        public int Threads { get; set; }

        public int MaxClockMhz { get; set; }

        public int CurrentClockMhz { get; set; }

        public int LoadPercent { get; set; }

        public string Socket { get; set; } = ValueFormat.Unknown;

        public string CacheText { get; set; } = ValueFormat.Unknown;

        public string Status { get; set; } = ValueFormat.Unknown;

        public string Architecture { get; set; } = ValueFormat.Unknown;

        public string ClockText => ValueFormat.Mhz(MaxClockMhz);

        public string CoreThreadText => Cores > 0 || Threads > 0
            ? string.Format("{0} core • {1} thread", Math.Max(0, Cores), Math.Max(0, Threads))
            : ValueFormat.Unknown;

        public string LoadText => ValueFormat.Percent(LoadPercent);

        public string CurrentClockText => ValueFormat.Mhz(CurrentClockMhz);
    }

    public sealed class MemoryInfo
    {
        public ulong TotalBytes { get; set; }

        public ulong AvailableBytes { get; set; }

        public int SpeedMhz { get; set; }

        public int TotalSlots { get; set; }

        public string MemoryType { get; set; } = ValueFormat.Unknown;

        public ObservableCollection<MemoryModuleInfo> Modules { get; } = new ObservableCollection<MemoryModuleInfo>();

        public double UsedPercent
        {
            get
            {
                if (TotalBytes == 0)
                {
                    return 0;
                }

                var used = TotalBytes > AvailableBytes ? TotalBytes - AvailableBytes : 0;
                return used * 100d / TotalBytes;
            }
        }

        public string UsedPercentText => ValueFormat.Percent(UsedPercent);

        public string TotalText => ValueFormat.Bytes(TotalBytes);

        public string UsedText => ValueFormat.Bytes(TotalBytes > AvailableBytes ? TotalBytes - AvailableBytes : 0);

        public string AvailableText => ValueFormat.Bytes(AvailableBytes);

        public string SpeedText => SpeedMhz > 0 ? SpeedMhz.ToString() + " MHz" : ValueFormat.Unknown;

        public string SlotText => TotalSlots > 0
            ? string.Format("{0} dari {1} slot", Modules.Count, TotalSlots)
            : string.Format("{0} modul", Modules.Count);

        public string UsageLine => string.Format("{0} terpakai dari {1}", UsedText, TotalText);
    }

    public sealed class MemoryModuleInfo
    {
        public string Slot { get; set; } = ValueFormat.Unknown;

        public ulong CapacityBytes { get; set; }

        public int SpeedMhz { get; set; }

        public string Manufacturer { get; set; } = ValueFormat.Unknown;

        public string PartNumber { get; set; } = ValueFormat.Unknown;

        public string Type { get; set; } = ValueFormat.Unknown;

        public string CapacityText => ValueFormat.Bytes(CapacityBytes);

        public string DetailText
        {
            get
            {
                var parts = new List<string>();

                if (SpeedMhz > 0)
                {
                    parts.Add(SpeedMhz + " MHz");
                }

                if (!string.IsNullOrWhiteSpace(Type) && Type != ValueFormat.Unknown)
                {
                    parts.Add(Type);
                }

                if (!string.IsNullOrWhiteSpace(Manufacturer) && Manufacturer != ValueFormat.Unknown)
                {
                    parts.Add(Manufacturer);
                }

                return parts.Count > 0 ? string.Join(" • ", parts) : ValueFormat.Unknown;
            }
        }
    }

    public sealed class OsInfo
    {
        public string Caption { get; set; } = ValueFormat.Unknown;

        public string Version { get; set; } = ValueFormat.Unknown;

        public string BuildNumber { get; set; } = ValueFormat.Unknown;

        public string Architecture { get; set; } = ValueFormat.Unknown;

        public string SerialNumber { get; set; } = ValueFormat.Unknown;

        public DateTime? InstallDate { get; set; }

        public DateTime? LastBootTime { get; set; }

        public string VersionLine => string.Format("{0} • Build {1}", ValueFormat.Text(Version), ValueFormat.Text(BuildNumber));

        public string InstallDateText => ValueFormat.ShortDate(InstallDate);

        public string LastBootText => ValueFormat.Date(LastBootTime);

        public string UptimeText => LastBootTime.HasValue
            ? ValueFormat.Duration(DateTime.Now - LastBootTime.Value)
            : ValueFormat.Unknown;
    }

    public sealed class BoardInfo
    {
        public string Manufacturer { get; set; } = ValueFormat.Unknown;

        public string Product { get; set; } = ValueFormat.Unknown;

        public string Version { get; set; } = ValueFormat.Unknown;

        public string SerialNumber { get; set; } = ValueFormat.Unknown;

        public string DisplayName
        {
            get
            {
                var manufacturer = ValueFormat.IsKnown(Manufacturer) ? Manufacturer.Trim() : string.Empty;
                var product = ValueFormat.IsKnown(Product) ? Product.Trim() : string.Empty;
                return string.Join(" ", new[] { manufacturer, product }.Where(part => !string.IsNullOrEmpty(part)));
            }
        }
    }

    public sealed class BiosInfo
    {
        public string Manufacturer { get; set; } = ValueFormat.Unknown;

        public string Version { get; set; } = ValueFormat.Unknown;

        public DateTime? ReleaseDate { get; set; }

        public string SerialNumber { get; set; } = ValueFormat.Unknown;

        public string ReleaseDateText => ValueFormat.ShortDate(ReleaseDate);

        public string DisplayName
        {
            get
            {
                var manufacturer = ValueFormat.IsKnown(Manufacturer) ? Manufacturer.Trim() : string.Empty;
                var version = ValueFormat.IsKnown(Version) ? Version.Trim() : string.Empty;
                return string.Join(" ", new[] { manufacturer, version }.Where(part => !string.IsNullOrEmpty(part)));
            }
        }
    }

    public sealed class GpuInfo
    {
        public string Name { get; set; } = ValueFormat.Unknown;

        public string DriverVersion { get; set; } = ValueFormat.Unknown;

        public DateTime? DriverDate { get; set; }

        public ulong MemoryBytes { get; set; }

        public string VideoProcessor { get; set; } = ValueFormat.Unknown;

        public string Status { get; set; } = ValueFormat.Unknown;

        public string MemoryText => MemoryBytes > 0 ? ValueFormat.Bytes(MemoryBytes) : ValueFormat.Unknown;

        public string DriverText => DriverVersion == ValueFormat.Unknown
            ? ValueFormat.Unknown
            : DriverDate.HasValue
                ? string.Format("{0} • {1}", DriverVersion, ValueFormat.ShortDate(DriverDate))
                : DriverVersion;
    }

    public sealed class BatteryInfo
    {
        public bool Present { get; set; }

        public string Name { get; set; } = ValueFormat.Unknown;

        public int ChargePercent { get; set; }

        public string Status { get; set; } = ValueFormat.Unknown;

        public int EstimatedMinutes { get; set; }

        public string ChargeText => Present ? ValueFormat.Percent(ChargePercent) : "Tidak terdeteksi";

        public string EstimatedText => EstimatedMinutes > 0 && EstimatedMinutes < 71582788
            ? ValueFormat.Duration(TimeSpan.FromMinutes(EstimatedMinutes))
            : ValueFormat.Unknown;

        public string SummaryText => Present
            ? string.Format("{0} • {1}", ChargeText, Status)
            : "Tidak ada baterai terdeteksi";

        public string Tone
        {
            get
            {
                if (!Present)
                {
                    return Common.Tone.Neutral;
                }

                if (ChargePercent <= 15)
                {
                    return Common.Tone.Bad;
                }

                return ChargePercent <= 30 ? Common.Tone.Warn : Common.Tone.Good;
            }
        }
    }
}
