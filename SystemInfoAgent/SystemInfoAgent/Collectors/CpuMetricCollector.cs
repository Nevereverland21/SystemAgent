using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using SystemInfoAgent.DTOs;

namespace SystemInfoAgent.Collectors
{
    public class CpuMetricCollector : IMetricCollector, IDisposable
    {
        private readonly PerformanceCounter _cpuCounter;

        public CpuMetricCollector()
        {
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            _cpuCounter.NextValue(); // Primera llamada para inicializar
        }

        public void Collect(SystemMetricsPayload payload)
        {
            payload.CpuUsagePercent = Math.Round(_cpuCounter.NextValue(), 2);
        }

        public void Dispose()
        {
            _cpuCounter?.Dispose();
        }
    }
}