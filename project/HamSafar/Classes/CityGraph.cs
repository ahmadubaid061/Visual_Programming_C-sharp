using System.Collections.Generic;
using System.Linq;

// No namespace, so CityData.cs can use this class without any changes
public class CityGraph
{
    private readonly Dictionary<string, Dictionary<string, decimal>> graph =
        new Dictionary<string, Dictionary<string, decimal>>();

    public void AddRoad(string a, string b, decimal km)
    {
        if (!graph.ContainsKey(a)) graph[a] = new Dictionary<string, decimal>();
        if (!graph.ContainsKey(b)) graph[b] = new Dictionary<string, decimal>();
        graph[a][b] = km;
        graph[b][a] = km;
    }

    // Dijkstra's algorithm. Returns null if there is no route.
    public decimal? ShortestDistance(string start, string end)
    {
        if (!graph.ContainsKey(start) || !graph.ContainsKey(end)) return null;

        var dist = new Dictionary<string, decimal>();
        foreach (var node in graph.Keys) dist[node] = decimal.MaxValue;
        dist[start] = 0;
        var unvisited = new HashSet<string>(graph.Keys);

        while (unvisited.Count > 0)
        {
            string current = unvisited.OrderBy(n => dist[n]).First();
            if (current == end || dist[current] == decimal.MaxValue) break;
            unvisited.Remove(current);

            foreach (var road in graph[current])
            {
                decimal total = dist[current] + road.Value;
                if (total < dist[road.Key]) dist[road.Key] = total;
            }
        }

        if (dist[end] == decimal.MaxValue) return null;
        return dist[end];
    }
}