using System.Collections.Generic;

namespace MuniLink.DataStructures
{
    /// <summary>
    /// Represents a node in a graph. Each node holds a value (e.g., ServiceRequest).
    /// </summary>
    internal class GraphNode<T> where T : notnull  
    {
        public T Value { get; }
        public Dictionary<GraphNode<T>, double> Neighbors { get; } // neighbor → edge weight

        public GraphNode(T value)
        {
            Value = value;
            Neighbors = new Dictionary<GraphNode<T>, double>();
        }

        public void AddNeighbor(GraphNode<T> neighbor, double weight)
        {
            Neighbors[neighbor] = weight;
        }
    }
}
