using System;
using System.Collections.Generic;
using System.Linq;

namespace AmbulanceAPI.Services
{
    public class RouteService
    {
        private Dictionary<string, List<(string, int)>> graph = new()
        {
            { "A", new List<(string,int)> { ("B", 5), ("C", 10) } },
            { "B", new List<(string,int)> { ("A", 5), ("D", 3) } },
            { "C", new List<(string,int)> { ("A", 10), ("D", 1) } },
            { "D", new List<(string,int)> { ("B", 3), ("C", 1) } }
        };

        public (int distance, List<string> path) GetShortestPath(string start, string end)
        {
            var distances = new Dictionary<string, int>();
            var previous = new Dictionary<string, string>();
            var nodes = new List<string>();

            foreach (var node in graph.Keys)
            {
                distances[node] = int.MaxValue;
                nodes.Add(node);
            }

            distances[start] = 0;

            while (nodes.Count > 0)
            {
                nodes = nodes.OrderBy(n => distances[n]).ToList();
                var smallest = nodes[0];
                nodes.Remove(smallest);

                if (smallest == end)
                {
                    var path = new List<string>();
                    while (previous.ContainsKey(smallest))
                    {
                        path.Insert(0, smallest);
                        smallest = previous[smallest];
                    }
                    path.Insert(0, start);
                    return (distances[end], path);
                }

                foreach (var neighbor in graph[smallest])
                {
                    var alt = distances[smallest] + neighbor.Item2;
                    if (alt < distances[neighbor.Item1])
                    {
                        distances[neighbor.Item1] = alt;
                        previous[neighbor.Item1] = smallest;
                    }
                }
            }

            return (int.MaxValue, new List<string>());
        }
    }
}