using System;
using System.Collections.Generic;
using ToolDiagnosaPC.Common;

namespace ToolDiagnosaPC.Models
{
    public sealed class DiagnosticSnapshot
    {
        public DateTime GeneratedAt { get; set; } = DateTime.Now;

        public HardwareInfo Hardware { get; set; } = new HardwareInfo();

        public DiskReport Disks { get; set; } = new DiskReport();

        public NetworkReport Network { get; set; } = new NetworkReport();

        public ServiceReport Services { get; set; } = new ServiceReport();

        public IReadOnlyList<Finding> Findings { get; set; } = new List<Finding>();

        public int HealthScore { get; set; } = 100;

        public string HealthTitle { get; set; } = "Belum dipindai";
    }
}
