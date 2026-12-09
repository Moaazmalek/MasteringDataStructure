
using Graph;

var graph = new Graph<string>();

// Add edges
graph.AddEdge("A", "B");
graph.AddEdge("A", "C");
graph.AddEdge("B", "D");
graph.AddEdge("C", "D");
graph.AddEdge("D", "E");

// Display
Console.WriteLine("Initial Graph:");
graph.Display();
