using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using ToolDiagnosaPC.Common;
using ToolDiagnosaPC.Models;
using ToolDiagnosaPC.Services;

namespace ToolDiagnosaPC.ViewModels
{
    public sealed class MainViewModel : ObservableObject
    {
        private readonly HardwareScanner _hardwareScanner = new HardwareScanner();
        private readonly DiskScanner _diskScanner = new DiskScanner();
        private readonly NetworkScanner _networkScanner = new NetworkScanner();
        private readonly ServiceScanner _serviceScanner = new ServiceScanner();
        private readonly FileDialogService _fileDialog = new FileDialogService();
        private readonly AsyncRelayCommand _scanCommand;
        private readonly AsyncRelayCommand _testNetworkCommand;
        private readonly RelayCommand _saveReportCommand;

        private HardwareInfo _hardware = new HardwareInfo();
        private DiskReport _disks = new DiskReport();
        private NetworkReport _network = new NetworkReport();
        private ServiceReport _services = new ServiceReport();
        private ICollectionView _servicesView;
        private bool _isBusy;
        private bool _hasData;
        private string _busyMessage = string.Empty;
        private string _statusMessage = "Menyiapkan pemindaian...";
        private string _lastScanText = "Belum dipindai";
        private string _testHost = "google.com";
        private string _searchText = string.Empty;
        private bool _showOnlyRunning = true;
        private string _serviceListSummary = "0 layanan ditampilkan";
        private int _selectedNavIndex;
        private int _healthScore;
        private string _healthTitle = "Menyiapkan";
        private string _healthTone = Tone.Info;
        private string _healthSummary = "Pemeriksaan awal sedang disiapkan.";
        private string _deviceName = Environment.MachineName;
        private string _osShort = "Windows";
        private string _deviceTypeText = "PC";

        public MainViewModel()
        {
            NavItems = new ObservableCollection<NavItem>
            {
                new NavItem(
                    "Ringkasan",
                    "Kondisi perangkat dalam satu tampilan",
                    "M3,13H11V3H3V13M3,21H11V15H3V21M13,21H21V11H13V21M13,3V9H21V3H13Z"),
                new NavItem(
                    "Hardware",
                    "Detail komponen dan sistem operasi",
                    "M9,2V4H7C5.9,4 5,4.9 5,6V8H3V10H5V12H3V14H5V16C5,17.1 5.9,18 7,18H9V20H11V18H13V20H15V18H17C18.1,18 19,17.1 19,16V14H21V12H19V10H21V8H19V6C19,4.9 18.1,4 17,4H15V2H13V4H11V2H9M7,6H17V18H7V6M9,8V16H15V8H9Z"),
                new NavItem(
                    "Jaringan",
                    "Uji DNS, ping, dan adaptor aktif",
                    "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M12,4C12.7,4 13.6,5.3 14.2,7.3H9.8C10.4,5.3 11.3,4 12,4M4.3,10H7.1C7,10.7 7,11.3 7,12C7,12.7 7,13.3 7.1,14H4.3C4.1,13.4 4,12.7 4,12C4,11.3 4.1,10.6 4.3,10M9.8,16.7H14.2C13.6,18.7 12.7,20 12,20C11.3,20 10.4,18.7 9.8,16.7M9,12C9,11.3 9,10.6 9.1,10H14.9C15,10.6 15,11.3 15,12C15,12.7 15,13.4 14.9,14H9.1C9,13.4 9,12.7 9,12M16.9,10H19.7C19.9,10.6 20,11.3 20,12C20,12.7 19.9,13.4 19.7,14H16.9C17,13.3 17,12.7 17,12C17,11.3 17,10.7 16.9,10M16.2,7.3C15.7,5.8 15.2,4.7 14.6,4.1C16.6,4.8 18.3,6.3 19.3,8.2C18.4,7.9 17.3,7.6 16.2,7.3M7.8,7.3C6.7,7.6 5.6,7.9 4.7,8.2C5.7,6.3 7.4,4.8 9.4,4.1C8.8,4.7 8.3,5.8 7.8,7.3M4.7,15.8C5.6,16.1 6.7,16.4 7.8,16.7C8.3,18.2 8.8,19.3 9.4,19.9C7.4,19.2 5.7,17.7 4.7,15.8M14.6,19.9C15.2,19.3 15.7,18.2 16.2,16.7C17.3,16.4 18.4,16.1 19.3,15.8C18.3,17.7 16.6,19.2 14.6,19.9Z"),
                new NavItem(
                    "Penyimpanan",
                    "Kapasitas, ruang kosong, dan kesehatan disk",
                    "M6,2H18A2,2 0 0,1 20,4V20A2,2 0 0,1 18,22H6A2,2 0 0,1 4,20V4A2,2 0 0,1 6,2M6,4V8H18V4H6M6,10V14H18V10H6M6,16V20H18V16H6M8,5H10V7H8V5M8,11H10V13H8V11M8,17H10V19H8V17Z"),
                new NavItem(
                    "Layanan",
                    "Daftar layanan Windows yang berjalan",
                    "M19.4,13A7.8,7.8 0 0,0 19.5,12C19.5,11.6 19.5,11.3 19.4,10.9L21.5,9.2C21.7,9.1 21.8,8.8 21.6,8.6L19.6,5.1C19.5,4.9 19.2,4.8 18.9,4.9L16.4,5.9C15.9,5.5 15.4,5.2 14.9,4.9L14.5,2.3C14.5,2.1 14.3,2 14.1,2H10.1C9.9,2 9.8,2.1 9.7,2.3L9.3,4.9C8.8,5.2 8.3,5.5 7.8,5.9L5.3,4.9C5.1,4.8 4.8,4.9 4.7,5.1L2.7,8.6C2.6,8.8 2.6,9.1 2.8,9.2L4.9,10.9C4.9,11.3 4.8,11.6 4.8,12C4.8,12.4 4.9,12.7 4.9,13.1L2.8,14.8C2.6,14.9 2.5,15.2 2.7,15.4L4.7,18.9C4.8,19.1 5.1,19.2 5.4,19.1L7.9,18.1C8.4,18.5 8.9,18.8 9.4,19.1L9.8,21.7C9.8,21.9 10,22 10.2,22H14.2C14.4,22 14.6,21.9 14.6,21.7L15,19.1C15.5,18.8 16,18.5 16.5,18.1L19,19.1C19.2,19.2 19.5,19.1 19.6,18.9L21.6,15.4C21.8,15.2 21.7,14.9 21.5,14.8L19.4,13M12,15.5A3.5,3.5 0 1,1 15.5,12A3.5,3.5 0 0,1 12,15.5Z")
            };

            Findings = new ObservableCollection<Finding>
            {
                new Finding("Menunggu pemindaian perangkat.", Tone.Neutral)
            };

            OverviewDetails = new ObservableCollection<InfoItem>();

            _scanCommand = new AsyncRelayCommand(ScanAsync, () => !IsBusy);
            _testNetworkCommand = new AsyncRelayCommand(TestNetworkAsync, () => !IsBusy);
            _saveReportCommand = new RelayCommand(SaveReport, () => HasData && !IsBusy);
        }

        public ObservableCollection<NavItem> NavItems { get; }

        public ObservableCollection<Finding> Findings { get; }

        public ObservableCollection<InfoItem> OverviewDetails { get; }

        public System.Windows.Input.ICommand ScanCommand => _scanCommand;

        public System.Windows.Input.ICommand TestNetworkCommand => _testNetworkCommand;

        public System.Windows.Input.ICommand SaveReportCommand => _saveReportCommand;

        public HardwareInfo Hardware
        {
            get => _hardware;
            private set => SetProperty(ref _hardware, value);
        }

        public DiskReport Disks
        {
            get => _disks;
            private set => SetProperty(ref _disks, value);
        }

        public NetworkReport Network
        {
            get => _network;
            private set => SetProperty(ref _network, value);
        }

        public ServiceReport Services
        {
            get => _services;
            private set => SetProperty(ref _services, value);
        }

        public ICollectionView ServicesView
        {
            get => _servicesView;
            private set => SetProperty(ref _servicesView, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    NotifyCommands();
                }
            }
        }

        public bool HasData
        {
            get => _hasData;
            private set
            {
                if (SetProperty(ref _hasData, value))
                {
                    NotifyCommands();
                }
            }
        }

        public string BusyMessage
        {
            get => _busyMessage;
            private set => SetProperty(ref _busyMessage, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value);
        }

        public string LastScanText
        {
            get => _lastScanText;
            private set => SetProperty(ref _lastScanText, value);
        }

        public string TestHost
        {
            get => _testHost;
            set => SetProperty(ref _testHost, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    RefreshServicesView();
                }
            }
        }

        public bool ShowOnlyRunning
        {
            get => _showOnlyRunning;
            set
            {
                if (SetProperty(ref _showOnlyRunning, value))
                {
                    RefreshServicesView();
                }
            }
        }

        public string ServiceListSummary
        {
            get => _serviceListSummary;
            private set => SetProperty(ref _serviceListSummary, value);
        }

        public int SelectedNavIndex
        {
            get => _selectedNavIndex;
            set
            {
                var index = Math.Max(0, Math.Min(NavItems.Count - 1, value));
                if (SetProperty(ref _selectedNavIndex, index))
                {
                    OnPropertyChanged(nameof(PageTitle));
                    OnPropertyChanged(nameof(PageSubtitle));
                }
            }
        }

        public string PageTitle => NavItems[SelectedNavIndex].Title;

        public string PageSubtitle => NavItems[SelectedNavIndex].Subtitle;

        public int HealthScore
        {
            get => _healthScore;
            private set => SetProperty(ref _healthScore, value);
        }

        public string HealthTitle
        {
            get => _healthTitle;
            private set => SetProperty(ref _healthTitle, value);
        }

        public string HealthTone
        {
            get => _healthTone;
            private set => SetProperty(ref _healthTone, value);
        }

        public string HealthSummary
        {
            get => _healthSummary;
            private set => SetProperty(ref _healthSummary, value);
        }

        public string DeviceName
        {
            get => _deviceName;
            private set => SetProperty(ref _deviceName, value);
        }

        public string OsShort
        {
            get => _osShort;
            private set => SetProperty(ref _osShort, value);
        }

        public string DeviceTypeText
        {
            get => _deviceTypeText;
            private set => SetProperty(ref _deviceTypeText, value);
        }

        public string AppVersion => "v1.0";

        public double MemoryUsagePercent => Hardware.Memory.UsedPercent;

        public double DiskUsagePercent => Disks.UsedPercent;

        public string CpuQuickText => Hardware.Cpu.Name;

        public string CpuQuickSub => Hardware.Cpu.CoreThreadText + " • " + Hardware.Cpu.ClockText;

        public string MemoryQuickText => Hardware.Memory.UsedPercentText;

        public string MemoryQuickSub => Hardware.Memory.UsageLine;

        public string DiskQuickText => Disks.FreeText;

        public string DiskQuickSub => string.Format("{0} volume • {1}", Disks.Volumes.Count, Disks.HealthSummary);

        public string NetworkQuickText => Network.Check.OverallStatus;

        public string NetworkQuickSub => Network.Check.SummaryText;

        public string GraphicsLabel => Hardware.Graphics.Count == 0
            ? "Tidak terdeteksi"
            : string.Join(", ", Hardware.Graphics.Select(gpu => gpu.Name));

        public async Task InitializeAsync()
        {
            if (HasData || IsBusy)
            {
                return;
            }

            await ScanAsync();
        }

        public async Task ScanAsync()
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;
            StatusMessage = "Pemindaian sedang berjalan...";

            try
            {
                BusyMessage = "Membaca informasi hardware...";
                Hardware = await Task.Run(() => _hardwareScanner.Scan());

                BusyMessage = "Memeriksa kondisi penyimpanan...";
                Disks = await Task.Run(() => _diskScanner.Scan());

                BusyMessage = "Menguji DNS dan ping...";
                Network = await _networkScanner.ScanAsync(TestHost);
                TestHost = Network.Check.Host;

                BusyMessage = "Mendata layanan Windows...";
                Services = await Task.Run(() => _serviceScanner.Scan());

                BuildServicesView();
                HasData = true;
                UpdateDerived();

                var now = DateTime.Now;
                LastScanText = "Terakhir dipindai " + now.ToString("HH:mm");
                StatusMessage = "Pemindaian selesai • " + now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                StatusMessage = "Pemindaian gagal • " + ex.Message;
                MessageBox.Show(
                    "Pemindaian tidak dapat diselesaikan.\n\n" + ex.Message,
                    "Diagnosa PC",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                BusyMessage = string.Empty;
                IsBusy = false;
            }
        }

        public async Task TestNetworkAsync()
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;
            BusyMessage = "Menguji DNS dan ping...";

            try
            {
                Network = await _networkScanner.ScanAsync(TestHost);
                TestHost = Network.Check.Host;
                UpdateDerived();

                LastScanText = "Jaringan diuji " + DateTime.Now.ToString("HH:mm");
                StatusMessage = Network.Check.SummaryText;
            }
            catch (Exception ex)
            {
                StatusMessage = "Uji jaringan gagal • " + ex.Message;
                MessageBox.Show(
                    "Uji jaringan tidak dapat diselesaikan.\n\n" + ex.Message,
                    "Diagnosa PC",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                BusyMessage = string.Empty;
                IsBusy = false;
            }
        }

        private void BuildServicesView()
        {
            ServicesView = CollectionViewSource.GetDefaultView(Services.Services);
            ServicesView.Filter = FilterService;
            RefreshServicesView();
        }

        private bool FilterService(object item)
        {
            var service = item as ServiceInfo;
            if (service == null)
            {
                return false;
            }

            if (ShowOnlyRunning && !service.IsRunning)
            {
                return false;
            }

            return service.Matches(SearchText);
        }

        private void RefreshServicesView()
        {
            if (ServicesView == null)
            {
                return;
            }

            ServicesView.Refresh();
            var visible = ServicesView.Cast<object>().Count();
            ServiceListSummary = string.Format("{0} dari {1} layanan ditampilkan", visible, Services.TotalCount);
        }

        private void UpdateDerived()
        {
            var findings = new List<Finding>();
            var score = 100;

            var failedDisks = Disks.PhysicalDisks
                .Where(disk => disk.HealthTone == Tone.Bad)
                .ToList();

            if (failedDisks.Count > 0)
            {
                score -= 25;
                findings.Add(new Finding(
                    string.Format("{0} disk fisik melaporkan status tidak sehat.", failedDisks.Count),
                    Tone.Bad));
            }
            else if (Disks.PhysicalWarningCount > 0)
            {
                score -= 12;
                findings.Add(new Finding("Ada disk fisik yang melaporkan peringatan kesehatan.", Tone.Warn));
            }

            foreach (var volume in Disks.Volumes.Where(volume => volume.IsCritical))
            {
                score -= 12;
                findings.Add(new Finding(
                    string.Format("Volume {0} hampir penuh ({1} tersedia).", volume.Letter, volume.FreeText),
                    Tone.Bad));
            }

            foreach (var volume in Disks.Volumes.Where(volume => volume.IsLow && !volume.IsCritical))
            {
                score -= 5;
                findings.Add(new Finding(
                    string.Format("Volume {0} mulai penuh ({1} tersedia).", volume.Letter, volume.FreeText),
                    Tone.Warn));
            }

            if (!Network.Check.DnsSuccess)
            {
                score -= 12;
                findings.Add(new Finding("Resolusi DNS gagal. Periksa konfigurasi DNS atau koneksi internet.", Tone.Bad));
            }

            if (!Network.Check.PingSuccess)
            {
                score -= 8;
                findings.Add(new Finding("Ping tidak mendapat balasan dari host pengujian.", Tone.Warn));
            }

            if (Hardware.Memory.UsedPercent > 90)
            {
                score -= 8;
                findings.Add(new Finding("Penggunaan memori sangat tinggi. Tutup aplikasi yang tidak diperlukan.", Tone.Warn));
            }
            else if (Hardware.Memory.UsedPercent > 82)
            {
                score -= 4;
                findings.Add(new Finding("Penggunaan memori cukup tinggi.", Tone.Warn));
            }

            if (Hardware.Battery.Present && Hardware.Battery.ChargePercent <= 15)
            {
                score -= 4;
                findings.Add(new Finding(
                    string.Format("Baterai lemah ({0}). Segera hubungkan ke adaptor daya.", Hardware.Battery.ChargeText),
                    Tone.Warn));
            }

            if (Services.TotalCount == 0)
            {
                score -= 10;
                findings.Add(new Finding("Daftar layanan Windows tidak dapat dibaca.", Tone.Warn));
            }

            findings.AddRange(Disks.Warnings.Select(warning => new Finding(warning, Tone.Warn)));
            findings.AddRange(Network.Warnings.Select(warning => new Finding(warning, Tone.Warn)));
            findings.AddRange(Hardware.Warnings.Select(warning => new Finding(warning, Tone.Warn)));

            if (Disks.HealthTone == Tone.Good && Disks.Volumes.Count > 0)
            {
                findings.Add(new Finding(
                    string.Format("Penyimpanan sehat dengan {0} ruang tersedia.", Disks.FreeText),
                    Tone.Good));
            }

            if (Network.Check.DnsSuccess && Network.Check.PingSuccess)
            {
                findings.Add(new Finding("Koneksi DNS dan ping berjalan normal.", Tone.Good));
            }

            if (Hardware.Memory.TotalBytes > 0 && Hardware.Memory.UsedPercent <= 82)
            {
                findings.Add(new Finding("Penggunaan memori dalam batas wajar.", Tone.Good));
            }

            if (findings.Count == 0)
            {
                findings.Add(new Finding("Tidak ditemukan masalah kritis pada perangkat.", Tone.Good));
            }

            score = Math.Max(0, Math.Min(100, score));
            HealthScore = score;
            HealthTone = score >= 85 ? Tone.Good : score >= 65 ? Tone.Warn : Tone.Bad;
            HealthTitle = score >= 85 ? "Kondisi Baik" : score >= 65 ? "Perlu Perhatian" : "Perlu Tindakan";
            HealthSummary = score >= 85
                ? "Pemeriksaan utama berjalan normal. Perangkat siap digunakan."
                : score >= 65
                    ? "Ada beberapa hal yang sebaiknya diperiksa sebelum diserahkan ke pengguna."
                    : "Ditemukan masalah yang perlu ditangani teknisi.";

            Findings.Clear();
            foreach (var finding in findings
                .GroupBy(item => item.Text)
                .Select(group => group.First())
                .Take(10))
            {
                Findings.Add(finding);
            }

            OverviewDetails.Clear();
            OverviewDetails.Add(new InfoItem("Nama perangkat", Hardware.ComputerName));
            OverviewDetails.Add(new InfoItem("Model", Hardware.DeviceTitle));
            OverviewDetails.Add(new InfoItem("Sistem operasi", Hardware.Os.Caption));
            OverviewDetails.Add(new InfoItem("Prosesor", Hardware.Cpu.Name));
            OverviewDetails.Add(new InfoItem(
                "Memori",
                string.Format("{0} • {1}", Hardware.Memory.TotalText, Hardware.Memory.SpeedText)));
            OverviewDetails.Add(new InfoItem("Grafis", GraphicsLabel));
            OverviewDetails.Add(new InfoItem("Waktu aktif", Hardware.Os.UptimeText));

            DeviceName = Hardware.ComputerName;
            DeviceTypeText = Hardware.DeviceTypeText;
            OsShort = Hardware.Os.Caption.Replace("Microsoft ", string.Empty) +
                      (string.IsNullOrWhiteSpace(Hardware.Os.Architecture) ? string.Empty : " • " + Hardware.Os.Architecture);

            OnPropertyChanged(string.Empty);
        }

        private void SaveReport()
        {
            if (!HasData)
            {
                return;
            }

            var suggestedName = string.Format(
                "DiagnosaPC_{0}_{1}.txt",
                SafeFileName(Hardware.ComputerName),
                DateTime.Now.ToString("yyyyMMdd_HHmm"));

            string path;
            try
            {
                path = _fileDialog.ChooseReportPath(suggestedName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dialog penyimpanan tidak dapat dibuka.\n\n" + ex.Message,
                    "Diagnosa PC",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                var snapshot = CreateSnapshot();
                _fileDialog.SaveReport(path, ReportBuilder.Build(snapshot));
                StatusMessage = "Laporan disimpan • " + Path.GetFileName(path);

                MessageBox.Show(
                    "Laporan diagnosa berhasil disimpan.\n\n" + path,
                    "Diagnosa PC",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Laporan tidak dapat disimpan.\n\n" + ex.Message,
                    "Diagnosa PC",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private DiagnosticSnapshot CreateSnapshot()
        {
            return new DiagnosticSnapshot
            {
                GeneratedAt = DateTime.Now,
                Hardware = Hardware,
                Disks = Disks,
                Network = Network,
                Services = Services,
                Findings = Findings.ToList(),
                HealthScore = HealthScore,
                HealthTitle = HealthTitle
            };
        }

        private void NotifyCommands()
        {
            _scanCommand.RaiseCanExecuteChanged();
            _testNetworkCommand.RaiseCanExecuteChanged();
            _saveReportCommand.RaiseCanExecuteChanged();
        }

        private static string SafeFileName(string value)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var clean = new string((value ?? "PC").Select(character => invalid.Contains(character) ? '_' : character).ToArray());
            return string.IsNullOrWhiteSpace(clean) ? "PC" : clean.Trim();
        }
    }
}
