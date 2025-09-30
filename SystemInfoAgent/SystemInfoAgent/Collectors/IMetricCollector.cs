using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SystemInfoAgent.DTOs;

namespace SystemInfoAgent.Collectors
{
    public interface IMetricCollector
    {
        void Collect(SystemMetricsPayload payload);
    }
}