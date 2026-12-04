using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using Microsoft.Win32;
using ToolDiagnosaPC.Common;
using ToolDiagnosaPC.Models;

namespace ToolDiagnosaPC.Services
{
    public sealed class ServiceScanner
    {
        public ServiceReport Scan()
        {
            var report = new ServiceReport();

            try
            {
                foreach (var controller in ServiceController.GetServices())
                {
                    using (controller)
                    {
                        report.Services.Add(ReadService(controller));
                    }
                }
            }
            catch (Exception ex)
            {
                report.Services.Add(new ServiceInfo
                {
                    Name = "Pembacaan layanan",
                    DisplayName = "Layanan tidak dapat dibaca",
                    Description = ex.Message,
                    Status = "Gagal",
                    StartType = ValueFormat.Unknown
                });
            }

            var ordered = report.Services
                .OrderByDescending(service => service.IsRunning)
                .ThenBy(service => service.DisplayName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            report.Services.Clear();
            foreach (var service in ordered)
            {
                report.Services.Add(service);
            }

            return report;
        }

        private static ServiceInfo ReadService(ServiceController controller)
        {
            var info = new ServiceInfo
            {
                Name = ValueFormat.Text(controller.ServiceName),
                DisplayName = ValueFormat.Text(controller.DisplayName)
            };

            try
            {
                var status = controller.Status;
                info.Status = status.ToString();
                info.IsRunning = status == ServiceControllerStatus.Running;
            }
            catch
            {
                info.Status = "Tidak diketahui";
            }

            try
            {
                info.CanStop = controller.CanStop;
            }
            catch
            {
                info.CanStop = false;
            }

            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + info.Name))
                {
                    if (key != null)
                    {
                        info.StartType = StartType(key.GetValue("Start"));
                        info.IsAutomatic = info.StartType == "Automatic";
                        info.IsDelayedAutomatic = info.IsAutomatic && Convert.ToInt32(key.GetValue("DelayedAutostart") ?? 0) == 1;

                        var description = key.GetValue("Description") as string;
                        if (!string.IsNullOrWhiteSpace(description))
                        {
                            info.Description = ValueFormat.Compact(description, 220);
                        }
                    }
                }
            }
            catch
            {
            }

            if (info.Description == "Tidak ada deskripsi.")
            {
                info.Description = "Layanan Windows " + info.Name;
            }

            return info;
        }

        private static string StartType(object value)
        {
            if (value == null)
            {
                return ValueFormat.Unknown;
            }

            int start;
            try
            {
                start = Convert.ToInt32(value);
            }
            catch
            {
                return ValueFormat.Unknown;
            }

            switch (start)
            {
                case 0:
                    return "Boot";
                case 1:
                    return "System";
                case 2:
                    return "Automatic";
                case 3:
                    return "Manual";
                case 4:
                    return "Disabled";
                default:
                    return ValueFormat.Unknown;
            }
        }
    }
}
