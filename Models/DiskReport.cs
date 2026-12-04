using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Models
{
    public sealed class DiskReport
    {
        public ObservableCollection<VolumeInfo> Volumes { get; } = new ObservableCollection<VolumeInfo>();

        public ObservableCollection<PhysicalDiskInfo> PhysicalDisks { get; } = new ObservableCollection<PhysicalDiskInfo>();

        public ObservableCollection<string> Warnings { get; } = new ObservableCollection<string>();

        public ulong TotalBytes => (ulong)Volumes.Where(volume => volume.IsFixed).Sum(volume => (decimal)volume.TotalBytes);

        public ulong FreeBytes => (ulong)Volumes.Where(volume => volume.IsFixed).Sum(volume => (decimal)volume.FreeBytes);

        public double UsedPercent => TotalBytes == 0
            ? 0
            : (TotalBytes - FreeBytes) * 100d / TotalBytes;

        public string TotalText => ValueFormat.Bytes(TotalBytes);

        public string FreeText => ValueFormat.Bytes(FreeBytes);

        public string UsedPercentText => ValueFormat.Percent(UsedPercent);

        public string UsageLine => string.Format("{0} tersedia dari {1}", FreeText, TotalText);

        public int CriticalVolumeCount => Volumes.Count(volume => volume.IsCritical);

        public int LowVolumeCount => Volumes.Count(volume => volume.IsLow && !volume.IsCritical);

        public int PhysicalWarningCount => PhysicalDisks.Count(disk => !disk.IsHealthy && disk.HealthTone != Tone.Neutral);

        public string HealthTone
        {
            get
            {
                if (CriticalVolumeCount > 0 || PhysicalDisks.Any(disk => disk.HealthTone == Tone.Bad))
                {
                    return Tone.Bad;
                }

                if (LowVolumeCount > 0 || PhysicalWarningCount > 0)
                {
                    return Tone.Warn;
                }

                return Tone.Good;
            }
        }

        public string HealthTitle
        {
            get
            {
                switch (HealthTone)
                {
                    case Tone.Bad:
                        return "Perlu tindakan";
                    case Tone.Warn:
                        return "Perlu perhatian";
                    default:
                        return "Sehat";
                }
            }
        }

        public string HealthSummary
        {
            get
            {
                if (CriticalVolumeCount > 0)
                {
                    return string.Format("{0} volume hampir penuh", CriticalVolumeCount);
                }

                if (PhysicalWarningCount > 0)
                {
                    return string.Format("{0} disk melaporkan peringatan", PhysicalWarningCount);
                }

                if (LowVolumeCount > 0)
                {
                    return string.Format("{0} volume mulai penuh", LowVolumeCount);
                }

                return "Ruang dan kesehatan disk normal";
            }
        }

        public string PhysicalSummary => PhysicalDisks.Count == 0
            ? "Data fisik tidak tersedia"
            : string.Format("{0} disk fisik terdeteksi", PhysicalDisks.Count);
    }

    public sealed class VolumeInfo
    {
        public string Letter { get; set; } = "?";

        public string Label { get; set; } = "Local Disk";

        public string FileSystem { get; set; } = ValueFormat.Unknown;

        public string DriveTypeText { get; set; } = ValueFormat.Unknown;

        public ulong TotalBytes { get; set; }

        public ulong FreeBytes { get; set; }

        public bool IsFixed { get; set; }

        public double UsedPercent => TotalBytes == 0
            ? 0
            : (TotalBytes - Math.Min(TotalBytes, FreeBytes)) * 100d / TotalBytes;

        public double FreePercent => TotalBytes == 0 ? 0 : FreeBytes * 100d / TotalBytes;

        public bool IsCritical => TotalBytes > 0 && FreePercent < 8;

        public bool IsLow => TotalBytes > 0 && FreePercent < 15;

        public string UsedPercentText => ValueFormat.Percent(UsedPercent);

        public string TotalText => ValueFormat.Bytes(TotalBytes);

        public string FreeText => ValueFormat.Bytes(FreeBytes);

        public string UsedText => ValueFormat.Bytes(TotalBytes > FreeBytes ? TotalBytes - FreeBytes : 0);

        public string Tone => IsCritical ? Common.Tone.Bad : IsLow ? Common.Tone.Warn : Common.Tone.Good;

        public string StateText => IsCritical ? "Kritis" : IsLow ? "Hampir penuh" : "Sehat";

        public string CapacityLine => string.Format("{0} terpakai • {1} tersedia", UsedText, FreeText);
    }

    public sealed class PhysicalDiskInfo
    {
        public int Index { get; set; }

        public string Model { get; set; } = ValueFormat.Unknown;

        public string MediaTypeText { get; set; } = "Tidak diketahui";

        public string BusTypeText { get; set; } = ValueFormat.Unknown;

        public ulong SizeBytes { get; set; }

        public string HealthText { get; set; } = "Tidak diketahui";

        public string HealthTone { get; set; } = Tone.Neutral;

        public bool IsHealthy => HealthTone == Tone.Good;

        public string SerialNumber { get; set; } = ValueFormat.Unknown;

        public string Firmware { get; set; } = ValueFormat.Unknown;

        public string OperationalStatus { get; set; } = ValueFormat.Unknown;

        public string SizeText => ValueFormat.Bytes(SizeBytes);

        public string Label => string.Format("Disk {0}", Index);
    }
}
