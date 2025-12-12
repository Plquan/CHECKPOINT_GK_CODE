class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        if (n == 1)
        {
            Console.WriteLine(0);
            return;
        }

        var adj = new List<int>[n];
        for (int i = 0; i < n; i++)
        {
            adj[i] = new List<int>();
        }

        int[] degree = new int[n];

        for (int i = 0; i < n - 1; i++)
        {
            string[] s = Console.ReadLine().Split();
            int u = int.Parse(s[0]);
            int v = int.Parse(s[1]);
            adj[u].Add(v);
            adj[v].Add(u);
            degree[u]++;
            degree[v]++;
        }

        Queue<int> leaves = new Queue<int>();
        for (int i = 0; i < n; i++)
        {
            if (degree[i] == 1) leaves.Enqueue(i);
        }

        int remaining = n;
        while (remaining > 2)
        {
            int sz = leaves.Count;
            remaining -= sz;
            for (int i = 0; i < sz; i++)
            {
                int leaf = leaves.Dequeue();
                foreach (int neighbor in adj[leaf])
                {
                    degree[neighbor]--;
                    if (degree[neighbor] == 1)
                    {
                        leaves.Enqueue(neighbor);
                    }
                }
            }
        }

        var centers = leaves.ToList();
        centers.Sort();
        Console.Write("Lít center: ");
        foreach (int c in centers)
        {
            Console.Write(c + " ");
        }
    }
}
