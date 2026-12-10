using System.Collections.Generic;

namespace ModManager;

internal sealed class SortGraph<T> where T : notnull
{
    public readonly Dictionary<T, HashSet<T>> Edges = new();
    private readonly Dictionary<T, HashSet<T>> forcedEdges = new();

    public void AddNode(T node)
    {
        if (!Edges.ContainsKey(node))
        {
            Edges[node] = [];
        }
    }

    public void AddEdge(T node, T dependency, bool forced)
    {
        AddNode(node);
        AddNode(dependency);

        if (forced)
        {
            if (!forcedEdges.ContainsKey(node))
            {
                forcedEdges[node] = [];
            }

            forcedEdges[node].Add(dependency);
        }
        else if (forcedEdges.Count > 0 && !Edges[node].Contains(dependency) && HasForcedPath(dependency, node))
        {
            return;
        }

        Edges[node].Add(dependency);
    }

    private bool HasForcedPath(T start, T destination)
    {
        var pending = new Stack<(T Node, bool HasForcedEdge)>();
        var visited = new HashSet<(T Node, bool HasForcedEdge)>();
        pending.Push((start, false));

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current))
            {
                continue;
            }

            if (EqualityComparer<T>.Default.Equals(current.Node, destination) && current.HasForcedEdge)
            {
                return true;
            }

            foreach (var next in Edges[current.Node])
            {
                var isForced = forcedEdges.TryGetValue(current.Node, out var edges) && edges.Contains(next);
                pending.Push((next, current.HasForcedEdge || isForced));
            }
        }

        return false;
    }
}
