using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ToolDiagnosaPC.Common;
using ToolDiagnosaPC.Models;

namespace ToolDiagnosaPC.Services
{
    public static class ReportBuilder
    {
        private const string Rule = "================================================================================";
        private const string ThinRule = "--------------------------------------------------------------------------------";

        public static string Build(DiagnosticSnapshot snapshot)
        {
            var builder = new StringBuilder();

            builder.AppendLine(Rule);
            builder.AppendLine("LAPORAN DIAGNOSA PC");
            builder.AppendLine("Toolkit pemeriksaan perangkat dan jaringan");
            builder.AppendLine(Rule);
            builder.AppendLine();

            AppendField(builder, "Waktu pemindaian", snapshot.GeneratedAt.ToString("dddd, dd MMMM yyyy • HH:mm:ss"));
            AppendField(builder, "Nama komputer", snapshot.Hardware.ComputerName);
            AppendField(builder, "Perangkat", snapshot.Hardware.DeviceTitle);
            AppendField(builder, "Sistem operasi", snapshot.Hardware.Os.Caption);
            AppendField(builder, "Skor kesehatan", string.Format("{0}/100 • {1}", snapshot.HealthScore, snapshot.HealthTitle));
            builder.AppendLine();

            AppendSection(builder, "1. RINGKASAN DIAGNOSA");
            AppendFindings(builder, snapshot.Findings);
            builder.AppendLine();

            AppendSection(builder, "2. INFORMASI HARDWARE");
            AppendHardware(builder, snapshot.Hardware);
            builder.AppendLine();

            AppendSection(builder, "3. KONDISI PENYIMPANAN");
            AppendDisks(builder, snapshot.Disks);
            builder.AppendLine();

            AppendSection(builder, "4. JARINGAN, DNS, DAN PING");
            AppendNetwork(builder, snapshot.Network);
            builder.AppendLine();

            AppendSection(builder, "5. LAYANAN WINDOWS");
            AppendServices(builder, snapshot.Services);
            builder.AppendLine();

            var warnings = CollectWarnings(snapshot);
            if (warnings.Count > 0)
            {
                AppendSection(builder, "6. CATATAN PEMINDAIAN");
                foreach (var warning in warnings)
                {
                    builder.AppendLine("- " + warning);
                }

                builder.AppendLine();
            }

            builder.AppendLine(ThinRule);
            builder.AppendLine("Laporan ini dihasilkan otomatis oleh Diagnosa PC.");
            builder.AppendLine("Beberapa informasi fisik dapat berbeda jika aplikasi tidak dijalankan sebagai administrator.");
            builder.AppendLine(ThinRule);

            return builder.ToString();
        }

        private static void AppendHardware(StringBuilder builder, HardwareInfo hardware)
        {
            builder.AppendLine("[Identitas perangkat]");
            AppendField(builder, "Nama komputer", hardware.ComputerName);
            AppendField(builder, "Merek", hardware.Manufacturer);
            AppendField(builder, "Model", hardware.Model);
            AppendField(builder, "Tipe perangkat", hardware.DeviceTypeText + " • " + hardware.ChassisType);
            AppendField(builder, "Serial perangkat", hardware.SerialNumber);
            AppendField(builder, "Domain / workgroup", hardware.Domain);
            builder.AppendLine();

            builder.AppendLine("[Sistem operasi]");
            AppendField(builder, "Edisi", hardware.Os.Caption);
            AppendField(builder, "Versi", hardware.Os.Version);
            AppendField(builder, "Build", hardware.Os.BuildNumber);
            AppendField(builder, "Arsitektur", hardware.Os.Architecture);
            AppendField(builder, "Tanggal instalasi", hardware.Os.InstallDateText);
            AppendField(builder, "Boot terakhir", hardware.Os.LastBootText);
            AppendField(builder, "Waktu aktif", hardware.Os.UptimeText);
            builder.AppendLine();

            builder.AppendLine("[Prosesor]");
            AppendField(builder, "Model", hardware.Cpu.Name);
            AppendField(builder, "Core / thread", hardware.Cpu.CoreThreadText);
            AppendField(builder, "Clock maksimum", hardware.Cpu.ClockText);
            AppendField(builder, "Clock saat ini", hardware.Cpu.CurrentClockText);
            AppendField(builder, "Socket", hardware.Cpu.Socket);
            AppendField(builder, "Cache", hardware.Cpu.CacheText);
            AppendField(builder, "Arsitektur", hardware.Cpu.Architecture);
            AppendField(builder, "Beban prosesor", hardware.Cpu.LoadText);
            AppendField(builder, "Status", hardware.Cpu.Status);
            builder.AppendLine();

            builder.AppendLine("[Memori]");
            AppendField(builder, "Kapasitas", hardware.Memory.TotalText);
            AppendField(builder, "Terpakai", string.Format("{0} ({1})", hardware.Memory.UsedText, hardware.Memory.UsedPercentText));
            AppendField(builder, "Tersedia", hardware.Memory.AvailableText);
            AppendField(builder, "Kecepatan", hardware.Memory.SpeedText);
            AppendField(builder, "Tipe", hardware.Memory.MemoryType);
            AppendField(builder, "Slot", hardware.Memory.SlotText);

            if (hardware.Memory.Modules.Count > 0)
            {
                builder.AppendLine("  Modul terpasang:");
                foreach (var module in hardware.Memory.Modules)
                {
                    builder.AppendLine(string.Format(
                        "  - {0}: {1} • {2}",
                        module.Slot,
                        module.CapacityText,
                        module.DetailText));
                }
            }

            builder.AppendLine();

            builder.AppendLine("[Motherboard dan BIOS]");
            AppendField(builder, "Motherboard", string.Format("{0} {1}", hardware.Board.Manufacturer, hardware.Board.Product));
            AppendField(builder, "Serial motherboard", hardware.Board.SerialNumber);
            AppendField(builder, "BIOS", string.Format("{0} {1}", hardware.Bios.Manufacturer, hardware.Bios.Version));
            AppendField(builder, "Tanggal BIOS", hardware.Bios.ReleaseDateText);
            builder.AppendLine();

            builder.AppendLine("[Kartu grafis]");
            if (hardware.Graphics.Count == 0)
            {
                builder.AppendLine("- Tidak terdeteksi");
            }
            else
            {
                foreach (var gpu in hardware.Graphics)
                {
                    builder.AppendLine("- " + gpu.Name);
                    builder.AppendLine("  Driver        : " + gpu.DriverText);
                    builder.AppendLine("  Memori        : " + gpu.MemoryText);
                    builder.AppendLine("  Status        : " + gpu.Status);
                }
            }

            builder.AppendLine();

            builder.AppendLine("[Baterai]");
            AppendField(builder, "Status", hardware.Battery.SummaryText);
            if (hardware.Battery.Present)
            {
                AppendField(builder, "Perkiraan sisa", hardware.Battery.EstimatedText);
            }
        }

        private static void AppendDisks(StringBuilder builder, DiskReport disks)
        {
            AppendField(builder, "Kapasitas internal", disks.TotalText);
            AppendField(builder, "Ruang tersedia", string.Format("{0} ({1})", disks.FreeText, ValueFormat.Percent(100 - disks.UsedPercent)));
            AppendField(builder, "Kondisi", disks.HealthTitle + " • " + disks.HealthSummary);
            AppendField(builder, "Disk fisik", disks.PhysicalSummary);
            builder.AppendLine();

            builder.AppendLine("[Volume]");
            if (disks.Volumes.Count == 0)
            {
                builder.AppendLine("- Tidak ada volume yang dapat dibaca");
            }
            else
            {
                foreach (var volume in disks.Volumes)
                {
                    builder.AppendLine(string.Format(
                        "{0} {1} ({2})",
                        volume.Letter,
                        volume.Label,
                        volume.FileSystem));
                    builder.AppendLine("  Tipe          : " + volume.DriveTypeText);
                    builder.AppendLine("  Kapasitas     : " + volume.TotalText);
                    builder.AppendLine("  Terpakai      : " + string.Format("{0} ({1})", volume.UsedText, volume.UsedPercentText));
                    builder.AppendLine("  Tersedia      : " + volume.FreeText);
                    builder.AppendLine("  Kondisi       : " + volume.StateText);
                }
            }

            builder.AppendLine();
            builder.AppendLine("[Disk fisik]");
            if (disks.PhysicalDisks.Count == 0)
            {
                builder.AppendLine("- Data disk fisik tidak tersedia");
            }
            else
            {
                foreach (var disk in disks.PhysicalDisks)
                {
                    builder.AppendLine(string.Format(
                        "Disk {0}: {1}",
                        disk.Index,
                        disk.Model));
                    builder.AppendLine("  Media         : " + disk.MediaTypeText);
                    builder.AppendLine("  Kapasitas     : " + disk.SizeText);
                    builder.AppendLine("  Bus           : " + disk.BusTypeText);
                    builder.AppendLine("  Kesehatan     : " + disk.HealthText);
                    builder.AppendLine("  Status        : " + disk.OperationalStatus);
                    builder.AppendLine("  Serial        : " + disk.SerialNumber);
                    builder.AppendLine("  Firmware      : " + disk.Firmware);
                }
            }
        }

        private static void AppendNetwork(StringBuilder builder, NetworkReport network)
        {
            var check = network.Check;

            AppendField(builder, "Host pengujian", check.Host);
            AppendField(builder, "Waktu pengujian", check.CheckedAt.ToString("dd MMM yyyy • HH:mm:ss"));
            AppendField(builder, "Status koneksi", check.OverallStatus);
            builder.AppendLine();

            builder.AppendLine("[DNS]");
            AppendField(builder, "Status", check.DnsStatusText);
            AppendField(builder, "Waktu resolusi", check.DnsTimeText);
            AppendField(builder, "Alamat ditemukan", check.DnsAddresses.Count.ToString());

            foreach (var address in check.DnsAddresses)
            {
                builder.AppendLine("  - " + address);
            }

            if (!check.DnsSuccess)
            {
                AppendField(builder, "Penyebab", check.DnsError);
            }

            builder.AppendLine();

            builder.AppendLine("[Ping]");
            AppendField(builder, "Status", check.PingStatusText);
            AppendField(builder, "Rata-rata", check.PingAverageText);
            AppendField(builder, "Minimum / maksimum", check.PingRangeText);
            AppendField(builder, "Paket diterima", check.PingPacketsText);
            AppendField(builder, "Packet loss", check.PingLossText);
            AppendField(builder, "TTL", check.PingTtlText);

            if (!check.PingSuccess)
            {
                AppendField(builder, "Penyebab", check.PingError);
            }

            builder.AppendLine();
            builder.AppendLine("[Server DNS]");
            if (network.DnsServers.Count == 0)
            {
                builder.AppendLine("- Menggunakan DNS otomatis dari DHCP");
            }
            else
            {
                foreach (var server in network.DnsServers)
                {
                    builder.AppendLine("- " + server);
                }
            }

            builder.AppendLine();
            builder.AppendLine("[Adaptor jaringan]");
            if (network.Adapters.Count == 0)
            {
                builder.AppendLine("- Tidak ada adaptor aktif terdeteksi");
            }
            else
            {
                foreach (var adapter in network.Adapters)
                {
                    builder.AppendLine("- " + adapter.Name + " • " + adapter.TypeText + " • " + adapter.StatusText);
                    builder.AppendLine("  Deskripsi     : " + adapter.Description);
                    builder.AppendLine("  Alamat IPv4   : " + adapter.Ipv4Text);
                    builder.AppendLine("  Gateway       : " + adapter.GatewayText);
                    builder.AppendLine("  DNS           : " + adapter.DnsText);
                    builder.AppendLine("  Kecepatan     : " + adapter.SpeedText);
                }
            }
        }

        private static void AppendServices(StringBuilder builder, ServiceReport services)
        {
            AppendField(builder, "Total layanan", services.TotalCount.ToString());
            AppendField(builder, "Sedang berjalan", services.RunningCount.ToString());
            AppendField(builder, "Berhenti", services.StoppedCount.ToString());
            AppendField(builder, "Start otomatis", services.AutomaticCount.ToString());
            AppendField(builder, "Otomatis delayed", services.DelayedCount.ToString());
            builder.AppendLine();

            builder.AppendLine("[Layanan yang berjalan]");
            var running = services.Services.Where(service => service.IsRunning).ToList();
            if (running.Count == 0)
            {
                builder.AppendLine("- Tidak ada layanan berjalan yang terbaca");
            }
            else
            {
                foreach (var service in running)
                {
                    builder.AppendLine(string.Format(
                        "- {0} | {1} | {2} | {3}",
                        service.Name,
                        service.DisplayName,
                        service.StartTypeText,
                        service.CanStopText == "Ya" ? "Dapat dihentikan" : "Tidak dapat dihentikan"));
                }
            }
        }

        private static void AppendFindings(StringBuilder builder, IReadOnlyList<Finding> findings)
        {
            if (findings.Count == 0)
            {
                builder.AppendLine("- Belum ada hasil diagnosa");
                return;
            }

            foreach (var finding in findings)
            {
                builder.AppendLine(string.Format("- [{0}] {1}", ToneLabel(finding.Tone), finding.Text));
            }
        }

        private static List<string> CollectWarnings(DiagnosticSnapshot snapshot)
        {
            var warnings = new List<string>();
            warnings.AddRange(snapshot.Hardware.Warnings);
            warnings.AddRange(snapshot.Disks.Warnings);
            warnings.AddRange(snapshot.Network.Warnings);
            return warnings.Distinct().ToList();
        }

        private static void AppendSection(StringBuilder builder, string title)
        {
            builder.AppendLine(ThinRule);
            builder.AppendLine(title.ToUpperInvariant());
            builder.AppendLine(ThinRule);
        }

        private static void AppendField(StringBuilder builder, string label, string value)
        {
            builder.AppendLine(string.Format("{0,-22}: {1}", label, ValueFormat.Text(value)));
        }

        private static string ToneLabel(string tone)
        {
            switch (tone)
            {
                case Tone.Good:
                    return "Baik";
                case Tone.Warn:
                    return "Perhatian";
                case Tone.Bad:
                    return "Masalah";
                default:
                    return "Info";
            }
        }
    }
}
