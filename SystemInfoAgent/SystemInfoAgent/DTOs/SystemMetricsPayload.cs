using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace SystemInfoAgent.DTOs
{
    public class SystemMetricsPayload
    {
        [JsonProperty("hostname")]
        public string Hostname { get; set; }

        [JsonProperty("os_name")]
        public string OsName { get; set; }

        [JsonProperty("processor")]
        public string Processor { get; set; }

        [JsonProperty("total_ram_gb")]
        public double TotalRamGb { get; set; }

        [JsonProperty("ram_usage_percent")]
        public double RamUsagePercent { get; set; }

        [JsonProperty("cpu_usage_percent")]
        public double CpuUsagePercent { get; set; }
    }
}