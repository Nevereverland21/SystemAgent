using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using SystemInfoAgent.DTOs;

namespace SystemInfoAgent.Collectors
{
    public class OsMetricCollector : IMetricCollector
    {
        public void Collect(SystemMetricsPayload payload)
        {
            // SO
            var osSearcher = new ManagementObjectSearcher("select * from Win32_OperatingSystem");
            var os = osSearcher.Get().GetEnumerator();
            os.MoveNext();
            payload.OsName = os.Current["Caption"].ToString();

            // Procesador
            var csSearcher = new ManagementObjectSearcher("select * from Win32_Processor");
            var proc = csSearcher.Get().GetEnumerator();
            proc.MoveNext();
            payload.Processor = proc.Current["Name"].ToString();
        }
    }
}