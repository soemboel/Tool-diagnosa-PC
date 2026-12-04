using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using ToolDiagnosaPC.Common;
using ToolDiagnosaPC.Models;

namespace ToolDiagnosaPC.Services
{
    public sealed class NetworkScanner
    {
        private const int PingAttempts = 4;
        private const int PingTimeoutMs = 2000;
        private static readonly byte[] PingPayload = System.Text.Encoding.ASCII.GetBytes("ToolDiagnosaPC-PingCheck-32Bytes");

        public async Task<NetworkReport> ScanAsync(string host)
        {
            var report = new NetworkReport();
            report.Check = await CheckHostAsync(NormalizeHost(host)).ConfigureAwait(false);
            ReadAdapters(report);

            if (!NetworkInterface.GetIsNetworkAvailable())
            {
                report.Warnings.Add("Tidak ada koneksi jaringan aktif yang terdeteksi.");
            }

            if (report.Adapters.Count == 0)
            {
                report.Warnings.Add("Tidak ada adaptor jaringan aktif dengan alamat IP.");
            }

            return report;
        }

        private static async Task<NetworkCheckResult> CheckHostAsync(string host)
        {
            var result = new NetworkCheckResult
            {
                Host = host,
                CheckedAt = DateTime.Now
            };

            var dnsWatch = Stopwatch.StartNew();
            var candidateAddresses = new List<IPAddress>();

            if (IPAddress.TryParse(host, out var directIp))
            {
                dnsWatch.Stop();
                result.DnsDurationMs = 0;
                result.DnsAddresses.Add(directIp.ToString());
                result.DnsSuccess = true;
                candidateAddresses.Add(directIp);
            }
            else
            {
                try
                {
                    var addresses = await Dns.GetHostAddressesAsync(host).ConfigureAwait(false);
                    dnsWatch.Stop();
                    result.DnsDurationMs = dnsWatch.ElapsedMilliseconds;

                    foreach (var address in addresses
                        .OrderBy(a => a.AddressFamily == AddressFamily.InterNetwork ? 0 : 1))
                    {
                        var text = address.ToString();
                        if (!result.DnsAddresses.Contains(text))
                        {
                            result.DnsAddresses.Add(text);
                            candidateAddresses.Add(address);
                        }
                    }

                    result.DnsSuccess = result.DnsAddresses.Count > 0;
                    if (!result.DnsSuccess)
                        result.DnsError = "DNS tidak mengembalikan alamat IP.";
                }
                catch (SocketException ex)
                {
                    dnsWatch.Stop();
                    result.DnsDurationMs = dnsWatch.ElapsedMilliseconds;
                    result.DnsError = "Host tidak dapat diresolusikan. " + ex.Message;
                }
                catch (Exception ex)
                {
                    dnsWatch.Stop();
                    result.DnsDurationMs = dnsWatch.ElapsedMilliseconds;
                    result.DnsError = "Pemeriksaan DNS gagal. " + ex.Message;
                }
            }

            result.PingAttempts = PingAttempts;

            if (candidateAddresses.Count == 0)
            {
                result.PingSuccess = false;
                result.PingError = "Host tidak dapat diresolusikan sehingga ping tidak dijalankan.";
                return result;
            }

            try
            {
                var received = 0;
                var times = new List<long>();
                var lastStatus = IPStatus.Unknown;
                string lastError = null;

                foreach (var targetIp in candidateAddresses.Take(3))
                {
                    received = 0;
                    times.Clear();
                    lastStatus = IPStatus.Unknown;
                    lastError = null;

                    for (var attempt = 0; attempt < PingAttempts; attempt++)
                    {
                        try
                        {
                            using (var ping = new Ping())
                            {
                                var options = new PingOptions(64, false);
                                var reply = await ping
                                    .SendPingAsync(targetIp, PingTimeoutMs, PingPayload, options)
                                    .ConfigureAwait(false);

                                lastStatus = reply.Status;

                                if (reply.Status == IPStatus.Success)
                                {
                                    received++;
                                    times.Add(reply.RoundtripTime);
                                    if (reply.Options != null && reply.Options.Ttl > 0)
                                        result.PingTtl = reply.Options.Ttl;
                                }
                            }
                        }
                        catch (PingException ex)
                        {
                            lastStatus = IPStatus.Unknown;
                            lastError = ex.InnerException != null
                                ? "Ping gagal. " + ex.InnerException.Message
                                : "Ping gagal. " + ex.Message;
                        }
                        catch (SocketException ex)
                        {
                            lastStatus = IPStatus.Unknown;
                            lastError = "Ping gagal. " + ex.Message;
                        }
                        catch (PlatformNotSupportedException ex)
                        {
                            lastStatus = IPStatus.Unknown;
                            lastError = "Ping tidak didukung di platform ini. " + ex.Message;
                        }

                        if (attempt < PingAttempts - 1)
                            await Task.Delay(120).ConfigureAwait(false);
                    }

                    if (received > 0)
                        break;
                }

                result.PingReceived = received;
                result.PingSuccess = received > 0;

                if (times.Count > 0)
                {
                    result.PingAverageMs = (long)Math.Round(times.Average());
                    result.PingMinMs = times.Min();
                    result.PingMaxMs = times.Max();
                }

                if (!result.PingSuccess)
                {
                    result.PingError = !string.IsNullOrWhiteSpace(lastError)
                        ? lastError
                        : PingStatusText(lastStatus);
                }
            }
            catch (Exception ex)
            {
                result.PingSuccess = false;
                result.PingReceived = 0;
                result.PingError = "Pemeriksaan ping gagal. " + ex.Message;
            }

            return result;
        }

        private static void ReadAdapters(NetworkReport report)
        {
            try
            {
                var adapters = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(nic => nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                  nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                    .OrderByDescending(nic => nic.OperationalStatus == OperationalStatus.Up)
                    .ThenBy(nic => nic.Name)
                    .ToList();

                foreach (var nic in adapters)
                {
                    try
                    {
                        var properties = nic.GetIPProperties();
                        var ipv4 = properties.UnicastAddresses
                            .Where(address => address.Address.AddressFamily == AddressFamily.InterNetwork)
                            .Select(address => address.Address.ToString())
                            .Distinct()
                            .ToList();
                        var gateways = properties.GatewayAddresses
                            .Where(gateway => gateway.Address != null &&
                                              !gateway.Address.Equals(IPAddress.Any) &&
                                              !gateway.Address.Equals(IPAddress.IPv6Any))
                            .Select(gateway => gateway.Address.ToString())
                            .Distinct()
                            .ToList();
                        var dns = properties.DnsAddresses
                            .Where(address => address != null)
                            .Select(address => address.ToString())
                            .Distinct()
                            .ToList();

                        var isUp = nic.OperationalStatus == OperationalStatus.Up;
                        if (!isUp && (ipv4.Count == 0 || gateways.Count == 0))
                        {
                            continue;
                        }

                        report.Adapters.Add(new AdapterInfo
                        {
                            Name = string.IsNullOrWhiteSpace(nic.Name) ? "Adaptor jaringan" : nic.Name,
                            Description = ValueFormat.Text(nic.Description, "Tanpa deskripsi"),
                            TypeText = AdapterType(nic.NetworkInterfaceType),
                            StatusText = AdapterStatus(nic.OperationalStatus),
                            IsUp = isUp,
                            SpeedText = SafeSpeed(nic),
                            Ipv4Text = ipv4.Count > 0 ? string.Join(", ", ipv4) : ValueFormat.Unknown,
                            GatewayText = gateways.Count > 0 ? string.Join(", ", gateways) : ValueFormat.Unknown,
                            DnsText = dns.Count > 0 ? string.Join(", ", dns) : "Otomatis"
                        });

                        foreach (var server in dns)
                        {
                            if (!report.DnsServers.Contains(server))
                            {
                                report.DnsServers.Add(server);
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                report.Warnings.Add("Informasi adaptor jaringan tidak dapat dibaca: " + ex.Message);
            }
        }

        private static string SafeSpeed(NetworkInterface nic)
        {
            try
            {
                return ValueFormat.Speed(nic.Speed);
            }
            catch
            {
                return ValueFormat.Unknown;
            }
        }

        private static string NormalizeHost(string value)
        {
            var host = (value ?? string.Empty).Trim();
            if (host.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                host = host.Substring(7);
            }
            else if (host.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                host = host.Substring(8);
            }

            var slash = host.IndexOfAny(new[] { '/', '?', '#' });
            if (slash >= 0)
            {
                host = host.Substring(0, slash);
            }

            if (host.StartsWith("[", StringComparison.Ordinal))
            {
                var closeBracket = host.IndexOf(']');
                if (closeBracket > 1)
                {
                    host = host.Substring(1, closeBracket - 1);
                }
            }
            else if (host.Count(ch => ch == ':') == 1)
            {
                var colon = host.IndexOf(':');
                if (colon > 0)
                {
                    host = host.Substring(0, colon);
                }
            }

            return string.IsNullOrWhiteSpace(host) ? "google.com" : host;
        }

        private static string AdapterType(NetworkInterfaceType type)
        {
            switch (type)
            {
                case NetworkInterfaceType.Ethernet:
                case NetworkInterfaceType.GigabitEthernet:
                case NetworkInterfaceType.FastEthernetT:
                case NetworkInterfaceType.FastEthernetFx:
                    return "Ethernet";
                case NetworkInterfaceType.Wireless80211:
                    return "Wi-Fi";
                case NetworkInterfaceType.Ppp:
                    return "PPP";
                case NetworkInterfaceType.Loopback:
                    return "Loopback";
                default:
                    return type.ToString();
            }
        }

        private static string AdapterStatus(OperationalStatus status)
        {
            switch (status)
            {
                case OperationalStatus.Up:
                    return "Aktif";
                case OperationalStatus.Down:
                    return "Nonaktif";
                case OperationalStatus.Dormant:
                    return "Siaga";
                case OperationalStatus.NotPresent:
                    return "Tidak terpasang";
                case OperationalStatus.LowerLayerDown:
                    return "Kabel terputus";
                default:
                    return status.ToString();
            }
        }

        private static string PingStatusText(IPStatus status)
        {
            switch (status)
            {
                case IPStatus.TimedOut:
                    return "Permintaan ping timeout. Host tidak membalas dalam batas waktu.";
                case IPStatus.DestinationHostUnreachable:
                    return "Host tujuan tidak dapat dijangkau.";
                case IPStatus.DestinationNetworkUnreachable:
                    return "Jaringan tujuan tidak dapat dijangkau.";
                case IPStatus.DestinationPortUnreachable:
                    return "Port tujuan tidak dapat dijangkau.";
                case IPStatus.TtlExpired:
                    return "Batas TTL habis sebelum host tujuan tercapai.";
                default:
                    return status == IPStatus.Unknown
                        ? "Ping tidak mendapat balasan."
                        : "Ping gagal: " + status + ".";
            }
        }
    }
}
