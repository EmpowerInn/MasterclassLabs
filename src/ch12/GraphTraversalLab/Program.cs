int[][] g = { new[] {1, 2}, new[] {3},
              new[] {3}, Array.Empty<int>() };
var visited = new HashSet<int> { 0 };
var q = new Queue<int>();
q.Enqueue(0);
while (q.Count > 0)
{
    int v = q.Dequeue();
    Console.Write(v + " ");
    foreach (int u in g[v])
        if (visited.Add(u)) q.Enqueue(u);
}
Console.WriteLine();
visited.Clear();
void Dfs(int v)
{
    if (!visited.Add(v)) return;
    Console.Write(v + " ");
    foreach (int u in g[v]) Dfs(u);
}
Dfs(0);
