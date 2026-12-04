using System;
using System.Collections.Generic;
using System.Linq;
using ToolDiagnosaPC.Common;
using ToolDiagnosaPC.Models;

namespace ToolDiagnosaPC.Services
{
    public sealed class HardwareScanner
    {
        public HardwareInfo Scan()
        {
            var info = new HardwareInfo();
            var totalMemory = 0UL;

            ReadComputerSystem(info, ref totalMemory);
            ReadOperatingSystem(info, totalMemory);
            ReadProcessor(info);
            ReadMemory(info);
            ReadBoard(info);
            ReadBios(info);
            ReadChassis(info);
            ReadGraphics(info);
            ReadBattery(info);

            if (info.Memory.TotalBytes == 0 && info.Memory.Modules.Count > 0)
            {
                info.Memory.TotalBytes = (ulong)info.Memory.Modules.Sum(module => (decimal)module.CapacityBytes);
            }

            if (info.Memory.AvailableBytes > info.Memory.TotalBytes)
            {
                info.Memory.AvailableBytes = info.Memory.TotalBytes;
            }

            if (info.Memory.SpeedMhz == 0 && info.Memory.Modules.Count > 0)
            {
                info.Memory.SpeedMhz = info.Memory.Modules.Max(module => module.SpeedMhz);
            }

            if (info.Memory.MemoryType == ValueFormat.Unknown && info.Memory.Modules.Count > 0)
            {
                info.Memory.MemoryType = info.Memory.Modules
                    .Select(module => module.Type)
                    .Where(type => !string.IsNullOrWhiteSpace(type) && type != ValueFormat.Unknown)
                    .GroupBy(type => type)
                    .OrderByDescending(group => group.Count())
                    .Select(group => group.Key)
                    .FirstOrDefault() ?? ValueFormat.Unknown;
            }

            return info;
        }

        private static void ReadComputerSystem(HardwareInfo info, ref ulong totalMemory)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_ComputerSystem"))
                {
                    info.ComputerName = Wmi.Text(item, "Name");
                    info.Manufacturer = Wmi.Text(item, "Manufacturer");
                    info.Model = Wmi.Text(item, "Model");
                    info.Domain = Wmi.Text(item, "Domain");
                    totalMemory = Wmi.Number(item, "TotalPhysicalMemory");
                    info.IsLaptop = Wmi.Integer(item, "PCSystemType") == 2;
                    break;
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi komputer tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadOperatingSystem(HardwareInfo info, ulong totalMemory)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_OperatingSystem"))
                {
                    info.Os.Caption = Wmi.Text(item, "Caption");
                    info.Os.Version = Wmi.Text(item, "Version");
                    info.Os.BuildNumber = Wmi.Text(item, "BuildNumber");
                    info.Os.Architecture = Wmi.Text(item, "OSArchitecture");
                    info.Os.SerialNumber = Wmi.Text(item, "SerialNumber");
                    info.Os.InstallDate = Wmi.Date(item, "InstallDate");
                    info.Os.LastBootTime = Wmi.Date(item, "LastBootUpTime");

                    var visibleMemory = Wmi.Number(item, "TotalVisibleMemorySize") * 1024;
                    var freeMemory = Wmi.Number(item, "FreePhysicalMemory") * 1024;

                    info.Memory.TotalBytes = totalMemory > 0 ? totalMemory : visibleMemory;
                    info.Memory.AvailableBytes = freeMemory;
                    break;
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi sistem operasi tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadProcessor(HardwareInfo info)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_Processor"))
                {
                    info.Cpu.Name = Wmi.Text(item, "Name");
                    info.Cpu.Cores = Wmi.Integer(item, "NumberOfCores");
                    info.Cpu.Threads = Wmi.Integer(item, "NumberOfLogicalProcessors");
                    info.Cpu.MaxClockMhz = Wmi.Integer(item, "MaxClockSpeed");
                    info.Cpu.CurrentClockMhz = Wmi.Integer(item, "CurrentClockSpeed");
                    info.Cpu.LoadPercent = Wmi.Integer(item, "LoadPercentage");
                    info.Cpu.Socket = Wmi.Text(item, "SocketDesignation");
                    info.Cpu.Status = Wmi.Text(item, "Status");
                    info.Cpu.Architecture = ProcessorArchitecture(Wmi.Integer(item, "Architecture"));
                    info.Cpu.CacheText = CacheText(item);
                    break;
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi prosesor tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadMemory(HardwareInfo info)
        {
            try
            {
                foreach (var array in Wmi.Query("SELECT * FROM Win32_PhysicalMemoryArray"))
                {
                    info.Memory.TotalSlots = Wmi.Integer(array, "MemoryDevices");
                    break;
                }
            }
            catch
            {
            }

            try
            {
                var index = 0;
                foreach (var item in Wmi.Query("SELECT * FROM Win32_PhysicalMemory"))
                {
                    index++;
                    var slot = Wmi.Text(item, "DeviceLocator");
                    if (slot == ValueFormat.Unknown)
                    {
                        slot = Wmi.Text(item, "BankLabel");
                    }

                    var speed = Wmi.Integer(item, "ConfiguredClockSpeed");
                    if (speed == 0)
                    {
                        speed = Wmi.Integer(item, "Speed");
                    }

                    info.Memory.Modules.Add(new MemoryModuleInfo
                    {
                        Slot = slot == ValueFormat.Unknown ? "Slot " + index : slot,
                        CapacityBytes = Wmi.Number(item, "Capacity"),
                        SpeedMhz = speed,
                        Manufacturer = Wmi.Text(item, "Manufacturer"),
                        PartNumber = Wmi.Text(item, "PartNumber"),
                        Type = MemoryType(Wmi.Integer(item, "SMBIOSMemoryType"))
                    });
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi modul memori tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadBoard(HardwareInfo info)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_BaseBoard"))
                {
                    info.Board.Manufacturer = Wmi.Text(item, "Manufacturer");
                    info.Board.Product = Wmi.Text(item, "Product");
                    info.Board.Version = Wmi.Text(item, "Version");
                    info.Board.SerialNumber = Wmi.Text(item, "SerialNumber");
                    break;
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi motherboard tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadBios(HardwareInfo info)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_BIOS"))
                {
                    info.Bios.Manufacturer = Wmi.Text(item, "Manufacturer");
                    info.Bios.Version = Wmi.Text(item, "SMBIOSBIOSVersion");
                    info.Bios.ReleaseDate = Wmi.Date(item, "ReleaseDate");
                    info.Bios.SerialNumber = Wmi.Text(item, "SerialNumber");
                    info.SerialNumber = info.Bios.SerialNumber;
                    break;
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi BIOS tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadChassis(HardwareInfo info)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_SystemEnclosure"))
                {
                    var chassis = Wmi.Numbers(item, "ChassisTypes").FirstOrDefault();
                    info.ChassisType = ChassisType(chassis);
                    if (chassis == 8 || chassis == 9 || chassis == 10 || chassis == 14)
                    {
                        info.IsLaptop = true;
                    }

                    break;
                }
            }
            catch
            {
            }
        }

        private static void ReadGraphics(HardwareInfo info)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_VideoController"))
                {
                    var name = Wmi.Text(item, "Name");
                    if (name == ValueFormat.Unknown)
                    {
                        continue;
                    }

                    info.Graphics.Add(new GpuInfo
                    {
                        Name = name,
                        DriverVersion = Wmi.Text(item, "DriverVersion"),
                        DriverDate = Wmi.Date(item, "DriverDate"),
                        MemoryBytes = Wmi.Number(item, "AdapterRAM"),
                        VideoProcessor = Wmi.Text(item, "VideoProcessor"),
                        Status = Wmi.Text(item, "Status")
                    });
                }
            }
            catch (Exception ex)
            {
                info.Warnings.Add("Informasi kartu grafis tidak dapat dibaca: " + ex.Message);
            }
        }

        private static void ReadBattery(HardwareInfo info)
        {
            try
            {
                foreach (var item in Wmi.Query("SELECT * FROM Win32_Battery"))
                {
                    var status = Wmi.Integer(item, "BatteryStatus");
                    info.Battery.Present = true;
                    info.Battery.Name = Wmi.Text(item, "Name");
                    info.Battery.ChargePercent = Math.Max(0, Math.Min(100, Wmi.Integer(item, "EstimatedChargeRemaining")));
                    info.Battery.EstimatedMinutes = Wmi.Integer(item, "EstimatedRunTime");
                    info.Battery.Status = BatteryStatus(status);
                    break;
                }
            }
            catch
            {
            }
        }

        private static string CacheText(System.Management.ManagementBaseObject item)
        {
            var l3 = Wmi.Number(item, "L3CacheSize");
            if (l3 > 0)
            {
                return "L3 " + ValueFormat.Bytes(l3 * 1024);
            }

            var l2 = Wmi.Number(item, "L2CacheSize");
            if (l2 > 0)
            {
                return "L2 " + ValueFormat.Bytes(l2 * 1024);
            }

            return ValueFormat.Unknown;
        }

        private static string ProcessorArchitecture(int value)
        {
            switch (value)
            {
                case 0:
                    return "x86";
                case 5:
                    return "ARM";
                case 9:
                    return "x64";
                case 12:
                    return "ARM64";
                default:
                    return ValueFormat.Unknown;
            }
        }

        private static string MemoryType(int value)
        {
            switch (value)
            {
                case 20:
                    return "DDR";
                case 21:
                    return "DDR2";
                case 22:
                    return "DDR2 FB-DIMM";
                case 24:
                    return "DDR3";
                case 26:
                    return "DDR4";
                case 27:
                    return "LPDDR";
                case 28:
                    return "LPDDR2";
                case 29:
                    return "LPDDR3";
                case 30:
                    return "LPDDR4";
                case 34:
                    return "DDR5";
                case 35:
                    return "LPDDR5";
                default:
                    return ValueFormat.Unknown;
            }
        }

        private static string ChassisType(int value)
        {
            switch (value)
            {
                case 3:
                    return "Desktop";
                case 4:
                    return "Low Profile Desktop";
                case 5:
                    return "Pizza Box";
                case 6:
                    return "Mini Tower";
                case 7:
                    return "Tower";
                case 8:
                    return "Portable";
                case 9:
                    return "Laptop";
                case 10:
                    return "Notebook";
                case 11:
                    return "Hand Held";
                case 14:
                    return "Sub Notebook";
                case 15:
                    return "Space-saving";
                case 16:
                    return "Lunch Box";
                case 17:
                    return "Main System Chassis";
                case 23:
                    return "Rack Mount";
                default:
                    return ValueFormat.Unknown;
            }
        }

        private static string BatteryStatus(int value)
        {
            switch (value)
            {
                case 1:
                    return "Menggunakan baterai";
                case 2:
                    return "Terhubung ke listrik";
                case 3:
                    return "Terisi penuh";
                case 4:
                    return "Baterai lemah";
                case 5:
                    return "Baterai kritis";
                case 6:
                    return "Sedang mengisi";
                case 7:
                    return "Mengisi daya";
                case 8:
                    return "Mengisi daya";
                case 9:
                    return "Mengisi daya";
                case 11:
                    return "Terisi sebagian";
                default:
                    return ValueFormat.Unknown;
            }
        }
    }
}
