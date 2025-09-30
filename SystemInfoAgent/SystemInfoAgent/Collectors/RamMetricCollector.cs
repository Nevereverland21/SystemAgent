using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using SystemInfoAgent.DTOs;

namespace SystemInfoAgent.Collectors
{
    public class RamMetricCollector : IMetricCollector
    {
        public void Collect(SystemMetricsPayload payload)
        {
            var osSearcher = new ManagementObjectSearcher("select * from Win32_OperatingSystem");
            var os = osSearcher.Get().GetEnumerator();
            os.MoveNext();

            var totalRamBytes = Convert.ToUInt64(os.Current["TotalVisibleMemorySize"]) * 1024;
            var freeRamBytes = Convert.ToUInt64(os.Current["FreePhysicalMemory"]) * 1024;
            var usedRamBytes = totalRamBytes - freeRamBytes;

            payload.TotalRamGb = Math.Round(totalRamBytes / Math.Pow(1024, 3), 2);
            payload.RamUsagePercent = Math.Round((double)usedRamBytes * 100 / totalRamBytes, 2);
        }
    }
}