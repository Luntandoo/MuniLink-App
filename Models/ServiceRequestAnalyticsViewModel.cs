using System.Collections.Generic;

namespace MuniLink.Models
{
    public class ServiceRequestAnalyticsViewModel
    {
        public int TotalRequests { get; set; }
        public int HighPriorityCount { get; set; }
        public int ResolvedCount { get; set; }
        public Dictionary<string, int> ByCategory { get; set; } = new();
        public int ClusterCount { get; set; }
        public int TopClusterSize { get; set; }
    }
}
