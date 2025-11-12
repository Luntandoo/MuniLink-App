using System;
using System.Collections.Generic;
using System.Linq;
using MuniLink.DataStructures;
using MuniLink.Models;

namespace MuniLink.Services
{
    /// <summary>
    /// Manages service requests using advanced data structures.
    /// Provides efficient lookup, priority ordering, clustering, and realistic status progression.
    /// </summary>
    public class ServiceRequestManager
    {
        // Core storage
        private readonly List<ServiceRequest> _requests = new();

        // AVL Tree: RequestId → ServiceRequest (for fast lookup)
        private readonly AVLTree<string, ServiceRequest> _avlById = new();

        // Min-Heap: Orders by Priority (1 = highest urgency)
        private readonly MinHeap<ServiceRequest> _priorityHeap;

        // Graph for MST-based clustering
        private readonly Graph<ServiceRequest> _graph = new();

        public ServiceRequestManager()
        {
            // Custom comparer: lower Priority number = higher urgency
            var priorityComparer = Comparer<ServiceRequest>.Create((a, b) =>
            {
                int priorityCompare = a.Priority.CompareTo(b.Priority);
                if (priorityCompare != 0)
                    return priorityCompare; // lower number comes first (min-heap)
                return a.SubmittedAt.CompareTo(b.SubmittedAt); // oldest first if tie
            });

            _priorityHeap = new MinHeap<ServiceRequest>(priorityComparer);
        }

        /// <summary>
        /// Adds a new service request and updates all data structures.
        /// </summary>
        public void AddRequest(ServiceRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            _requests.Add(request);
            _avlById.Insert(request.RequestId, request);
            _priorityHeap.Insert(request);
            _graph.AddNode(request);
        }

        /// <summary>
        /// Finds a service request by its unique ID.
        /// </summary>
        public ServiceRequest? GetByRequestId(string requestId)
        {
            return _avlById.TryGetValue(requestId, out var request) ? request : null;
        }

        /// <summary>
        /// Simulates automatic status progression for realism:
        /// - "Submitted" → "In Progress" after 2 minutes
        /// - "In Progress" → "Resolved" after 5 minutes
        /// </summary>
        private void UpdateRequestStatuses()
        {
            var now = DateTime.UtcNow;
            foreach (var req in _requests)
            {
                if (req.Status == "Submitted" && (now - req.SubmittedAt).TotalMinutes >= 2)
                {
                    req.Status = "In Progress";
                }
                else if (req.Status == "In Progress" && (now - req.SubmittedAt).TotalMinutes >= 5)
                {
                    req.Status = "Resolved";
                }
            }
        }

        /// <summary>
        /// Returns all service requests (with auto-updated status).
        /// </summary>
        public IReadOnlyList<ServiceRequest> GetAllRequests()
        {
            UpdateRequestStatuses();
            return _requests.ToList();
        }

        /// <summary>
        /// Returns top N urgent service requests using the min-heap (with updated status).
        /// </summary>
        public List<ServiceRequest> GetTopUrgentRequests(int count = 10)
        {
            UpdateRequestStatuses();
            var top = new List<ServiceRequest>();
            var heapCopy = _priorityHeap.Clone(); // safe to mutate

            while (top.Count < count && !heapCopy.IsEmpty())
            {
                top.Add(heapCopy.ExtractMin());
            }

            return top;
        }

        /// <summary>
        /// Builds a graph where edges represent proximity or category match.
        /// Then computes MST-based clusters of related requests.
        /// </summary>
        public List<List<ServiceRequest>> GetRequestClusters()
        {
            UpdateRequestStatuses(); // Ensure latest status before clustering
            var nodes = _requests;
            if (nodes.Count <= 1)
                return nodes.Select(r => new List<ServiceRequest> { r }).ToList();

            var freshGraph = new Graph<ServiceRequest>();
            foreach (var req in nodes)
            {
                freshGraph.AddNode(req);
            }

            const double MAX_DISTANCE = 0.01; // ~1.1 km
            for (int i = 0; i < nodes.Count; i++)
            {
                for (int j = i + 1; j < nodes.Count; j++)
                {
                    var r1 = nodes[i];
                    var r2 = nodes[j];

                    if (r1.Category == r2.Category || IsGeographicallyClose(r1, r2, MAX_DISTANCE))
                    {
                        double weight = CalculateDistance(r1, r2);
                        freshGraph.AddEdge(r1, r2, weight);
                    }
                }
            }

            return MST.GetClusters(freshGraph);
        }

        // Helper: Euclidean distance (simplified)
        private double CalculateDistance(ServiceRequest a, ServiceRequest b)
        {
            double dx = a.Latitude - b.Latitude;
            double dy = a.Longitude - b.Longitude;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private bool IsGeographicallyClose(ServiceRequest a, ServiceRequest b, double maxDist)
        {
            return CalculateDistance(a, b) <= maxDist;
        }
    }
}