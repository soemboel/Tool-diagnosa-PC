using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Models
{
    public sealed class NetworkReport
    {
        public NetworkCheckResult Check { get; set; } = new NetworkCheckResult();

        public ObservableCollection<string> DnsServers { get; } = new ObservableCollection<string>();

        public ObservableCollection<AdapterInfo> Adapters { get; } = new ObservableCollection<AdapterInfo>();

        public ObservableCollection<string> Warnings { get; } = new ObservableCollection<string>();

        public bool HasDnsServers => DnsServers.Count > 0;

        public string DnsServerSummary => DnsServers.Count == 0
            ? "Menggunakan DNS otomatis dari DHCP"
            : string.Join(" • ", DnsServers);

        public string DnsServerCountText => DnsServers.Count == 0
            ? "Tidak ada DNS statis"
            : string.Format("{0} server DNS", DnsServers.Count);

        public bool HasAdapters => Adapters.Count > 0;

        public string AdapterCountText => Adapters.Count == 0
            ? "Tidak ada adaptor aktif"
            : string.Format("{0} adaptor aktif", Adapters.Count);

        public string ActiveAdapterText => Adapters.Count == 0
            ? "Tidak terdeteksi"
            : Adapters[0].Name;
    }

    public sealed class NetworkCheckResult
    {
        public string Host { get; set; } = "google.com";

        public DateTime CheckedAt { get; set; } = DateTime.Now;

        public bool DnsSuccess { get; set; }

        public long DnsDurationMs { get; set; }

        public List<string> DnsAddresses { get; } = new List<string>();

        public string DnsError { get; set; } = string.Empty;

        public bool PingSuccess { get; set; }

        public int PingAttempts { get; set; }

        public int PingReceived { get; set; }

        public long PingAverageMs { get; set; }

        public long PingMinMs { get; set; }

        public long PingMaxMs { get; set; }

        public int PingTtl { get; set; }

        public string PingError { get; set; } = string.Empty;

        public string DnsStatusText => DnsSuccess ? "Berhasil" : "Gagal";

        public string DnsTone => DnsSuccess ? Tone.Good : Tone.Bad;

        public string DnsAddressText => DnsAddresses.Count == 0
            ? "Tidak ada alamat yang ditemukan"
            : string.Join(Environment.NewLine, DnsAddresses);

        public string DnsTimeText => DnsSuccess
            ? string.Format("{0} ms", DnsDurationMs)
            : ValueFormat.Unknown;

        public string DnsTimeLabel => DnsSuccess ? "Waktu resolusi" : "Penyebab";

        public string DnsMessage => DnsSuccess
            ? string.Format("{0} alamat ditemukan", DnsAddresses.Count)
            : (string.IsNullOrWhiteSpace(DnsError) ? "Belum diuji" : DnsError);

        public bool HasDnsError => !DnsSuccess && !string.IsNullOrWhiteSpace(DnsError);

        public string PingStatusText => PingSuccess ? "Berhasil" : "Gagal";

        public string PingTone => PingSuccess ? Tone.Good : Tone.Bad;

        public string PingAverageText => PingSuccess
            ? string.Format("{0} ms", PingAverageMs)
            : ValueFormat.Unknown;

        public string PingRangeText => PingSuccess
            ? string.Format("{0}–{1} ms", PingMinMs, PingMaxMs)
            : ValueFormat.Unknown;

        public string PingLossText => PingAttempts == 0
            ? ValueFormat.Unknown
            : string.Format("{0}%", Math.Round((PingAttempts - PingReceived) * 100d / PingAttempts));

        public string PingPacketsText => PingAttempts == 0
            ? ValueFormat.Unknown
            : string.Format("{0} dari {1} paket", PingReceived, PingAttempts);

        public string PingTtlText => PingSuccess && PingTtl > 0 ? PingTtl.ToString() : ValueFormat.Unknown;

        public bool HasPingError => !PingSuccess && !string.IsNullOrWhiteSpace(PingError);

        public string CheckedAtText => CheckedAt.ToString("HH:mm:ss");

        public string OverallTone
        {
            get
            {
                if (DnsSuccess && PingSuccess)
                {
                    return Tone.Good;
                }

                if (DnsSuccess || PingSuccess)
                {
                    return Tone.Warn;
                }

                return Tone.Bad;
            }
        }

        public string OverallStatus
        {
            get
            {
                if (DnsSuccess && PingSuccess)
                {
                    return "Terhubung";
                }

                if (DnsSuccess || PingSuccess)
                {
                    return "Sebagian";
                }

                return "Tidak terhubung";
            }
        }

        public string SummaryText
        {
            get
            {
                if (DnsSuccess && PingSuccess)
                {
                    return string.Format("DNS dan ping berhasil • {0} ms", PingAverageMs);
                }

                if (DnsSuccess)
                {
                    return "DNS berhasil, tetapi ping tidak mendapat balasan";
                }

                if (PingSuccess)
                {
                    return "Ping berhasil, tetapi resolusi DNS gagal";
                }

                return "DNS dan ping tidak berhasil";
            }
        }
    }

    public sealed class AdapterInfo
    {
        public string Name { get; set; } = ValueFormat.Unknown;

        public string Description { get; set; } = ValueFormat.Unknown;

        public string TypeText { get; set; } = "Jaringan";

        public string StatusText { get; set; } = ValueFormat.Unknown;

        public bool IsUp { get; set; }

        public string SpeedText { get; set; } = ValueFormat.Unknown;

        public string Ipv4Text { get; set; } = ValueFormat.Unknown;

        public string GatewayText { get; set; } = ValueFormat.Unknown;

        public string DnsText { get; set; } = ValueFormat.Unknown;

        public string Tone => IsUp ? Common.Tone.Good : Common.Tone.Neutral;

        public string DetailText
        {
            get
            {
                var parts = new List<string>();

                if (!string.IsNullOrWhiteSpace(Ipv4Text) && Ipv4Text != ValueFormat.Unknown)
                {
                    parts.Add("IP " + Ipv4Text);
                }

                if (!string.IsNullOrWhiteSpace(GatewayText) && GatewayText != ValueFormat.Unknown)
                {
                    parts.Add("Gateway " + GatewayText);
                }

                if (!string.IsNullOrWhiteSpace(SpeedText) && SpeedText != ValueFormat.Unknown)
                {
                    parts.Add(SpeedText);
                }

                return parts.Count > 0 ? string.Join(" • ", parts) : ValueFormat.Unknown;
            }
        }
    }
}
