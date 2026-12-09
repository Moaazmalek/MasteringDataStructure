using System.Reflection.Metadata.Ecma335;

namespace Graph
{
    public class Graph<T> where T : notnull
    {
        private readonly Dictionary<T, List<T>> _adjacencyList = [];
        // Add a new vertex
        public void AddVertix(T vertex)
        {
            if (_adjacencyList.ContainsKey(vertex)) return;
            _adjacencyList[vertex] = [];
        }
        public void AddEdge(T vertex1, T vertex2)
        {
            // Ensure both vertices exist
            AddVertix(vertex1);
            AddVertix(vertex2);

            // add the connection in both directions
            if (!_adjacencyList[vertex1].Contains(vertex2))
                _adjacencyList[vertex1].Add(vertex2);
            if (!_adjacencyList[vertex2].Contains(vertex2))
                _adjacencyList[vertex2].Add(vertex1);
        }
        public void RemoveEdge(T vertex1, T vertex2)
        {
            if (!_adjacencyList.TryGetValue(vertex1, out List<T>? value) ||
                !_adjacencyList.TryGetValue(vertex2, out List<T>? value1))
                return;
            value.Remove(vertex2);
            value1.Remove(vertex1);
        }

        public void RemoveVertex(T vertex)
        {
            if (!_adjacencyList.ContainsKey(vertex))
                return;
            foreach (var neighbor in _adjacencyList[vertex])
                _adjacencyList[neighbor].Remove(vertex);
            _adjacencyList.Remove(vertex);
        }
        public bool HasEdge(T vertex1, T vertex2)
        {
            return _adjacencyList.ContainsKey(vertex1) &&
                _adjacencyList[vertex1].Contains(vertex2);
        }
        public void Display()
        {
            foreach (var vertex in _adjacencyList)
            {
                Console.Write($"{vertex.Key} -> ");
                Console.WriteLine(string.Join(", ", vertex.Value));
            }
        }
        public void BFS(T start) 
        {
            if (!_adjacencyList.ContainsKey(start)) return;
            var visited = new HashSet<T>();
            var queue = new Queue<T>();

            visited.Add(start);
            queue.Enqueue(start);

            while(queue.Count > 0)
            {
                T current = queue.Dequeue();

                Console.WriteLine(current);
                foreach(T neighbor in _adjacencyList[current])
                {
                    if (visited.Add(neighbor))
                    {
                        queue.Enqueue(neighbor);
                    }
                }

            }
        }
        public void DFS(T start)
        {
            if (!_adjacencyList.ContainsKey(start)) return;
            var visited = new HashSet<T>();
            DFSRecursive(start, visited);
        }
        private void DFSRecursive(T current, HashSet<T> visited)
        {
            visited.Add(current);
            Console.WriteLine(current);

            foreach(var neighbor in _adjacencyList[current])
            {
                if (!visited.Contains(neighbor))
                {
                    DFSRecursive(neighbor, visited);
                }
            }
        }
    }
}