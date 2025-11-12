using System;
using System.Collections.Generic;
using System.Linq;

namespace MuniLink.DataStructures
{
    /// <summary>
    /// Computes the Minimum Spanning Tree (MST) of a graph using Prim's algorithm.
    /// Used to identify clusters of related service requests.
    /// </summary>
    public static class MST
    {
        /// <summary>
        /// Computes the MST of the given graph and returns the edges in the MST.
        /// </summary>
        public static List<(T From, T To, double Weight)> Prim<T>(Graph<T> graph)
            where T : notnull  // ← ADD CONSTRAINT
        {
            if (graph == null)
                throw new ArgumentNullException(nameof(graph));

            var nodes = graph.GetInternalNodes();
            if (nodes.Count == 0)
                return new List<(T, T, double)>();

            var mstEdges = new List<(T, T, double)>();
            var visited = new HashSet<GraphNode<T>>();
            var minHeap = new MinHeap<(double, GraphNode<T>, GraphNode<T>)>(
                Comparer<(double, GraphNode<T>, GraphNode<T>)>.Create((a, b) => a.Item1.CompareTo(b.Item1))
            );

            var startNode = nodes[0];
            visited.Add(startNode);

            foreach (var (neighbor, weight) in startNode.Neighbors)
            {
                minHeap.Insert((weight, neighbor, startNode));
            }

            while (!minHeap.IsEmpty() && visited.Count < nodes.Count)
            {
                var (weight, node, from) = minHeap.ExtractMin();

                if (visited.Contains(node))
                    continue;

                visited.Add(node);
                mstEdges.Add((from.Value, node.Value, weight));

                foreach (var (neighbor, edgeWeight) in node.Neighbors)
                {
                    if (!visited.Contains(neighbor))
                    {
                        minHeap.Insert((edgeWeight, neighbor, node));
                    }
                }
            }

            return mstEdges;
        }

        /// <summary>
        /// Converts MST edges into clusters (connected components).
        /// </summary>
        public static List<List<T>> GetClusters<T>(Graph<T> graph)
            where T : notnull  // ← ADD CONSTRAINT
        {
            var allNodes = graph.GetNodes().ToList();
            var visited = new HashSet<T>();
            var clusters = new List<List<T>>();

            foreach (var node in allNodes)
            {
                if (!visited.Contains(node))
                {
                    var componentGraph = ExtractConnectedComponent(graph, node, visited);
                    var mstEdges = Prim(componentGraph);
                    var cluster = new List<T> { node };
                    foreach (var (_, to, _) in mstEdges)
                    {
                        cluster.Add(to);
                    }
                    clusters.Add(cluster.Distinct().ToList());
                }
            }

            return clusters;
        }

        private static Graph<T> ExtractConnectedComponent<T>(Graph<T> fullGraph, T start, HashSet<T> visited)
            where T : notnull  // ← ADD CONSTRAINT
        {
            var component = new Graph<T>();
            var queue = new Queue<T>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (visited.Contains(current)) continue;

                visited.Add(current);
                component.AddNode(current);

                foreach (var (from, to, weight) in fullGraph.GetEdges())
                {
                    // Use Equals with proper null safety — but T is notnull, so safe
                    if (from.Equals(current) && !visited.Contains(to))
                    {
                        component.AddNode(to);
                        component.AddEdge(from, to, weight);
                        queue.Enqueue(to);
                    }
                    else if (to.Equals(current) && !visited.Contains(from))
                    {
                        component.AddNode(from);
                        component.AddEdge(from, to, weight);
                        queue.Enqueue(from);
                    }
                }
            }

            return component;
        }
    }
}