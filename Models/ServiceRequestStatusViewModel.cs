using System;
using System.Collections.Generic;

namespace MuniLink.Models
{
    /// <summary>
    /// ViewModel for the Service Request Status page.
    /// </summary>
    public class ServiceRequestStatusViewModel
    {
        /// <summary>
        /// The RequestId entered by the user for lookup.
        /// </summary>
        public string RequestId { get; set; } = string.Empty;

        /// <summary>
        /// The single service request if searching by ID.
        /// </summary>
        public ServiceRequest? Request { get; set; }

        /// <summary>
        /// List of all service requests (for display when no ID is searched).
        /// Will be ordered by priority using a Min-Heap.
        /// </summary>
        public List<ServiceRequest> AllRequests { get; set; } = new();

        /// <summary>
        /// Top N urgent requests (extracted from Min-Heap).
        /// </summary>
        public List<ServiceRequest> TopUrgentRequests { get; set; } = new();

        /// <summary>
        /// Clusters of related service requests (from Graph MST).
        /// Each inner list is a connected component.
        /// </summary>
        public List<List<ServiceRequest>> RequestClusters { get; set; } = new();
    }
}