using System;
using System.Collections.Generic;
using System.Linq;

namespace MuniLink.DataStructures
{
    /// <summary>
    /// An undirected weighted graph implemented using adjacency lists.
    /// Used to model relationships between service requests (e.g., proximity, category).
    /// </summary>
    public class Graph<T> where T : notnull  // ← ADD THIS CONSTRAINT
    {
        private readonly Dictionary<T, GraphNode<T>> _nodes = new();

        public void AddNode(T value)
        {
            if (!_nodes.ContainsKey(value))
            {
                _nodes[value] = new GraphNode<T>(value);
            }
        }

        public void AddEdge(T from, T to, double weight)
        {
            if (!_nodes.ContainsKey(from) || !_nodes.ContainsKey(to))
                throw new ArgumentException("Both nodes must be added before creating an edge.");

            var fromNode = _nodes[from];
            var toNode = _nodes[to];

            // Undirected graph: add edge in both directions
            fromNode.AddNeighbor(toNode, weight);
            toNode.AddNeighbor(fromNode, weight);
        }

        public bool HasNode(T value) => _nodes.ContainsKey(value);

        public IReadOnlyList<T> GetNodes() => _nodes.Keys.ToList().AsReadOnly();

        public IEnumerable<(T From, T To, double Weight)> GetEdges()
        {
            var seen = new HashSet<(T, T)>();
            foreach (var fromNode in _nodes.Values)
            {
                foreach (var (toNode, weight) in fromNode.Neighbors)
                {
                    var key = (fromNode.Value, toNode.Value);
                    var reverseKey = (toNode.Value, fromNode.Value);
                    if (!seen.Contains(reverseKey))
                    {
                        seen.Add(key);
                        yield return (fromNode.Value, toNode.Value, weight);
                    }
                }
            }
        }

        /// <summary>
        /// Returns the graph nodes as a list of GraphNode<T> for MST processing.
        /// </summary>
        internal IReadOnlyList<GraphNode<T>> GetInternalNodes() => _nodes.Values.ToList().AsReadOnly();
    }
}
