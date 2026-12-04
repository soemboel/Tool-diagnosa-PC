using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ToolDiagnosaPC.Common;
using ToolDiagnosaPC.Models;

namespace ToolDiagnosaPC.Services
{
    public sealed class DiskScanner
    {
        private const string StorageScope = @"root\Microsoft\Windows\Storage";

        public DiskReport Scan()
        {
            var report = new DiskReport();
            ReadVolumes(report);
            ReadPhysicalDisks(report);

            if (report.PhysicalDisks.Count > 0 &&
                report.PhysicalDisks.All(disk => disk.HealthTone == Tone.Neutral))
            {
                report.Warnings.Add("Status kesehatan fisik disk tidak tersedia. Jalankan aplikasi sebagai administrator untuk hasil yang lebih lengkap.");
            }

            return report;
        }

        private static void ReadVolumes(DiskReport report)
        {
            try
            {
                foreach (var drive in DriveInfo.GetDrives().OrderBy(drive => drive.Name))
                {
                    try
                    {
                        if (!drive.IsReady ||
                            drive.DriveType == DriveType.Network ||
                            drive.DriveType == DriveType.CDRom ||
                            drive.DriveType == DriveType.NoRootDirectory)
                        {
                            continue;
                        }

                        var letter = drive.Name.TrimEnd('\\');
                        var volume = new VolumeInfo
                        {
                            Letter = letter,
                            Label = string.IsNullOrWhiteSpace(drive.VolumeLabel) ? "Local Disk" : drive.VolumeLabel.Trim(),
                            FileSystem = ValueFormat.Text(drive.DriveFormat),
                            DriveTypeText = DriveTypeLabel(drive.DriveType),
                            TotalBytes = (ulong)drive.TotalSize,
                            FreeBytes = (ulong)drive.AvailableFreeSpace,
                            IsFixed = drive.DriveType == DriveType.Fixed
                        };

                        report.Volumes.Add(volume);

                        if (volume.IsCritical)
                        {
                            report.Warnings.Add(string.Format("Volume {0} hanya menyisakan {1} ruang kosong.", volume.Letter, volume.FreeText));
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                report.Warnings.Add("Daftar volume tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadPhysicalDisks(DiskReport report)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM MSFT_PhysicalDisk", StorageScope))
                {
                    var mediaType = Wmi.Integer(item, "MediaType");
                    var busType = Wmi.Integer(item, "BusType");
                    var health = Wmi.Integer(item, "HealthStatus");
                    var operational = Wmi.Numbers(item, "OperationalStatus").FirstOrDefault();

                    report.PhysicalDisks.Add(new PhysicalDiskInfo
                    {
                        Index = Wmi.Integer(item, "DeviceId"),
                        Model = Wmi.Text(item, "FriendlyName"),
                        MediaTypeText = MediaType(mediaType),
                        BusTypeText = BusType(busType),
                        SizeBytes = Wmi.Number(item, "Size"),
                        HealthText = HealthText(health),
                        HealthTone = HealthTone(health),
                        SerialNumber = Wmi.Text(item, "SerialNumber"),
                        Firmware = Wmi.Text(item, "FirmwareVersion"),
                        OperationalStatus = OperationalStatus(operational)
                    });
                }
            }
            catch (Exception ex)
            {
                report.Warnings.Add("Data kesehatan disk tidak dapat dibaca: " + ex.Message);
            }

            if (report.PhysicalDisks.Count > 0)
            {
                return;
            }

            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_DiskDrive"))
                {
                    var status = Wmi.Text(item, "Status");
                    var predictedFailure = Wmi.Flag(item, "PredictFailure");
                    var media = Wmi.Text(item, "MediaType");

                    report.PhysicalDisks.Add(new PhysicalDiskInfo
                    {
                        Index = Wmi.Integer(item, "Index"),
                        Model = Wmi.Text(item, "Model"),
                        MediaTypeText = media.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0
                            ? "SSD"
                            : media.IndexOf("Fixed", StringComparison.OrdinalIgnoreCase) >= 0
                                ? "HDD"
                                : ValueFormat.Compact(media, 28),
                        BusTypeText = Wmi.Text(item, "InterfaceType"),
                        SizeBytes = Wmi.Number(item, "Size"),
                        HealthText = predictedFailure ? "Prediksi kegagalan" : status,
                        HealthTone = predictedFailure ? Tone.Bad : status.Equals("OK", StringComparison.OrdinalIgnoreCase) ? Tone.Good : Tone.Warn,
                        SerialNumber = Wmi.Text(item, "SerialNumber"),
                        Firmware = Wmi.Text(item, "FirmwareRevision"),
                        OperationalStatus = status
                    });
                }
            }
            catch (Exception ex)
            {
                report.Warnings.Add("Data disk fisik tidak dapat dibaca: " + ex.Message);
            }
        }

        private static string DriveTypeLabel(DriveType type)
        {
            switch (type)
            {
                case System.IO.DriveType.Fixed:
                    return "Penyimpanan internal";
                case System.IO.DriveType.Removable:
                    return "Penyimpanan lepas";
                default:
                    return type.ToString();
            }
        }

        private static string MediaType(int value)
        {
            switch (value)
            {
                case 3:
                    return "HDD";
                case 4:
                    return "SSD";
                case 5:
                    return "SCM";
                default:
                    return "Tidak diketahui";
            }
        }

        private static string BusType(int value)
        {
            switch (value)
            {
                case 1:
                    return "SCSI";
                case 2:
                    return "ATAPI";
                case 3:
                    return "ATA";
                case 7:
                    return "USB";
                case 8:
                    return "RAID";
                case 10:
                    return "SAS";
                case 11:
                    return "SATA";
                case 12:
                    return "SD";
                case 13:
                    return "MMC";
                case 14:
                    return "Virtual";
                case 16:
                    return "Storage Spaces";
                case 17:
                    return "NVMe";
                case 18:
                    return "SCM";
                case 19:
                    return "UFS";
                default:
                    return ValueFormat.Unknown;
            }
        }

        private static string HealthText(int value)
        {
            switch (value)
            {
                case 0:
                    return "Sehat";
                case 1:
                    return "Peringatan";
                case 2:
                    return "Tidak sehat";
                default:
                    return "Tidak diketahui";
            }
        }

        private static string HealthTone(int value)
        {
            switch (value)
            {
                case 0:
                    return Tone.Good;
                case 1:
                    return Tone.Warn;
                case 2:
                    return Tone.Bad;
                default:
                    return Tone.Neutral;
            }
        }

        private static string OperationalStatus(int value)
        {
            switch (value)
            {
                case 2:
                    return "OK";
                case 3:
                    return "Degraded";
                case 4:
                    return "Stressed";
                case 5:
                    return "Predictive Failure";
                case 6:
                    return "Error";
                case 7:
                    return "Non-recoverable Error";
                case 8:
                    return "Starting";
                case 9:
                    return "Stopping";
                case 10:
                    return "Stopped";
                case 11:
                    return "In Service";
                case 12:
                    return "No Contact";
                case 13:
                    return "Lost Communication";
                case 14:
                    return "Aborted";
                case 15:
                    return "Dormant";
                case 16:
                    return "Supporting Entity in Error";
                default:
                    return ValueFormat.Unknown;
            }
        }
    }
}
