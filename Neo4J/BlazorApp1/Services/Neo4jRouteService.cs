using Neo4j.Driver;

namespace BlazorApp1.Services;

// Echter Graph-Knoten (Node) mit Nachbarn und Position für die Anzeige
public class CityNode
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int X { get; set; }
    public int Y { get; set; }
    public List<CityNode> Neighbors { get; } = [];
}

public enum SearchAlgorithm
{
    Neo4jShortestPath,
    IterativeBfs,
    RecursiveDfs
}

public record RouteSearchResult(
    List<CityNode> Path,
    List<CityNode> VisitedOrder,
    string AlgorithmName,
    string Explanation
);

public class Neo4jRouteService : IAsyncDisposable
{
    private readonly IDriver _driver;

    // Bekannte Positionen für eine schöne Karten-Anordnung (unbekannte Nodes werden automatisch platziert)
    private static readonly Dictionary<string, (int X, int Y)> KnownPositions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Gmünd"] = (120, 75),
        ["Waidhofen/Thaya"] = (310, 60),
        ["Horn"] = (500, 90),
        ["Weitra"] = (95, 200),
        ["Zwettl"] = (265, 200),
        ["Rastenfeld"] = (420, 190),
        ["Krems"] = (570, 200),
        ["Tulln"] = (700, 165),
        ["Ottenschlag"] = (240, 325),
        ["Spitz"] = (420, 315),
        ["St. Pölten"] = (580, 330),
        ["Wien"] = (745, 275),
        // Zusätzliche Städte, falls sie in der Neo4j-Datenbank existieren:
        ["Melk"] = (380, 415),
        ["Linz"] = (140, 415),
        ["Graz"] = (650, 425)
    };

    public Neo4jRouteService()
    {
        var uri = "neo4j://localhost:7687";
        var user = "neo4j";
        var password = "insy1234";

        _driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
    }

    // 1. Städte und Verbindungen in Neo4j anlegen
    public async Task CreateSampleDataAsync()
    {
        await using var session = _driver.AsyncSession();

        await session.RunAsync(@"
            MATCH (z:Stadt {name: 'Zwettl'})-[r:ROUTE_NACH]-(h:Stadt {name: 'Horn'})
            DELETE r");

        var createQuery = @"
            MERGE (weitra:Stadt {name: 'Weitra'})
            MERGE (gmuend:Stadt {name: 'Gmünd'})
            MERGE (zwettl:Stadt {name: 'Zwettl'})
            MERGE (waidhofen:Stadt {name: 'Waidhofen/Thaya'})
            MERGE (rastenfeld:Stadt {name: 'Rastenfeld'})
            MERGE (horn:Stadt {name: 'Horn'})
            MERGE (ottenschlag:Stadt {name: 'Ottenschlag'})
            MERGE (spitz:Stadt {name: 'Spitz'})
            MERGE (krems:Stadt {name: 'Krems'})
            MERGE (stpoelten:Stadt {name: 'St. Pölten'})
            MERGE (tulln:Stadt {name: 'Tulln'})
            MERGE (wien:Stadt {name: 'Wien'})

            MERGE (weitra)-[:ROUTE_NACH]->(gmuend)
            MERGE (gmuend)-[:ROUTE_NACH]->(weitra)

            MERGE (weitra)-[:ROUTE_NACH]->(zwettl)
            MERGE (zwettl)-[:ROUTE_NACH]->(weitra)

            MERGE (gmuend)-[:ROUTE_NACH]->(zwettl)
            MERGE (zwettl)-[:ROUTE_NACH]->(gmuend)

            MERGE (gmuend)-[:ROUTE_NACH]->(waidhofen)
            MERGE (waidhofen)-[:ROUTE_NACH]->(gmuend)

            MERGE (zwettl)-[:ROUTE_NACH]->(waidhofen)
            MERGE (waidhofen)-[:ROUTE_NACH]->(zwettl)

            MERGE (waidhofen)-[:ROUTE_NACH]->(horn)
            MERGE (horn)-[:ROUTE_NACH]->(waidhofen)

            MERGE (zwettl)-[:ROUTE_NACH]->(rastenfeld)
            MERGE (rastenfeld)-[:ROUTE_NACH]->(zwettl)

            MERGE (rastenfeld)-[:ROUTE_NACH]->(horn)
            MERGE (horn)-[:ROUTE_NACH]->(rastenfeld)

            MERGE (rastenfeld)-[:ROUTE_NACH]->(krems)
            MERGE (krems)-[:ROUTE_NACH]->(rastenfeld)

            MERGE (horn)-[:ROUTE_NACH]->(krems)
            MERGE (krems)-[:ROUTE_NACH]->(horn)

            MERGE (zwettl)-[:ROUTE_NACH]->(ottenschlag)
            MERGE (ottenschlag)-[:ROUTE_NACH]->(zwettl)

            MERGE (ottenschlag)-[:ROUTE_NACH]->(spitz)
            MERGE (spitz)-[:ROUTE_NACH]->(ottenschlag)

            MERGE (spitz)-[:ROUTE_NACH]->(krems)
            MERGE (krems)-[:ROUTE_NACH]->(spitz)

            MERGE (krems)-[:ROUTE_NACH]->(stpoelten)
            MERGE (stpoelten)-[:ROUTE_NACH]->(krems)

            MERGE (krems)-[:ROUTE_NACH]->(tulln)
            MERGE (tulln)-[:ROUTE_NACH]->(krems)

            MERGE (stpoelten)-[:ROUTE_NACH]->(wien)
            MERGE (wien)-[:ROUTE_NACH]->(stpoelten)

            MERGE (tulln)-[:ROUTE_NACH]->(wien)
            MERGE (wien)-[:ROUTE_NACH]->(tulln)";

        await session.RunAsync(createQuery);
    }

    // 2. Alle echten Neo4j-Nodes inkl. ihrer Nachbar-Nodes laden
    public async Task<List<CityNode>> GetGraphNodesAsync()
    {
        await using var session = _driver.AsyncSession();

        var nodesByName = new Dictionary<string, CityNode>(StringComparer.Ordinal);

        // Alle Stadt-Nodes aus Neo4j lesen
        var nodeResult = await session.RunAsync("MATCH (s:Stadt) RETURN s ORDER BY s.name");
        int unknownIndex = 0;

        await nodeResult.ForEachAsync(record =>
        {
            var neoNode = record["s"].As<INode>();
            var name = neoNode["name"].As<string>();

            int x, y;
            if (KnownPositions.TryGetValue(name, out var pos))
            {
                (x, y) = pos;
            }
            else
            {
                // Unbekannte Nodes automatisch sauber in einer unteren Reihe platzieren
                x = 120 + (unknownIndex % 5) * 150;
                y = 435 + (unknownIndex / 5) * 90;
                unknownIndex++;
            }

            nodesByName[name] = new CityNode
            {
                Id = neoNode.ElementId,
                Name = name,
                X = x,
                Y = y
            };
        });

        // Alle Kanten aus Neo4j lesen und direkt als Nachbar-Nodes verknüpfen
        var edgeResult = await session.RunAsync(@"
            MATCH (a:Stadt)-[:ROUTE_NACH]->(b:Stadt)
            RETURN a.name AS von, b.name AS nach");

        await edgeResult.ForEachAsync(record =>
        {
            var fromName = record["von"].As<string>();
            var toName = record["nach"].As<string>();

            if (nodesByName.TryGetValue(fromName, out var fromNode) &&
                nodesByName.TryGetValue(toName, out var toNode))
            {
                if (!fromNode.Neighbors.Contains(toNode))
                    fromNode.Neighbors.Add(toNode);
                if (!toNode.Neighbors.Contains(fromNode))
                    toNode.Neighbors.Add(fromNode);
            }
        });

        foreach (var node in nodesByName.Values)
        {
            node.Neighbors.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));
        }

        return nodesByName.Values.OrderBy(n => n.Name).ToList();
    }

    // 3. Kürzeste Route direkt über Neo4j Cypher abfragen (gibt CityNodes zurück)
    public async Task<List<CityNode>> GetNeo4jShortestPathAsync(
        CityNode startNode,
        CityNode endNode,
        Dictionary<string, CityNode> nodeLookup)
    {
        await using var session = _driver.AsyncSession();

        var readQuery = @"
            MATCH pfad = shortestPath((start:Stadt {name: $start})-[:ROUTE_NACH*]-(ziel:Stadt {name: $ziel}))
            RETURN nodes(pfad) AS staedte";

        var result = await session.RunAsync(readQuery, new { start = startNode.Name, ziel = endNode.Name });
        var routeNodes = new List<CityNode>();

        await result.ForEachAsync(record =>
        {
            var nodes = record["staedte"].As<List<INode>>();
            routeNodes = nodes
                .Select(n => n["name"].As<string>())
                .Where(nodeLookup.ContainsKey)
                .Select(name => nodeLookup[name])
                .ToList();
        });

        return routeNodes;
    }

    // 4. Einheitliche Suche mit echten CityNode-Objekten
    public async Task<RouteSearchResult> SearchRouteAsync(
        CityNode startNode,
        CityNode endNode,
        SearchAlgorithm algorithm,
        List<CityNode> allNodes)
    {
        if (startNode == endNode)
        {
            return new RouteSearchResult(
                [startNode],
                [startNode],
                algorithm.ToString(),
                "Start- und Zielknoten sind identisch."
            );
        }

        if (algorithm == SearchAlgorithm.Neo4jShortestPath)
        {
            var lookup = allNodes.ToDictionary(n => n.Name, StringComparer.Ordinal);
            var path = await GetNeo4jShortestPathAsync(startNode, endNode, lookup);
            return new RouteSearchResult(
                path,
                [],
                "Neo4j shortestPath()",
                "Cypher-Abfrage direkt in der Neo4j-Datenbank (interne Breitensuche nach den wenigsten Schritten)."
            );
        }

        return algorithm == SearchAlgorithm.IterativeBfs
            ? FindRouteIterativeBfs(startNode, endNode)
            : FindRouteRecursiveDfs(startNode, endNode);
    }

    // ITERATIVE SUCHE (BFS mit Queue direkt auf CityNode-Objekten)
    private static RouteSearchResult FindRouteIterativeBfs(CityNode startNode, CityNode endNode)
    {
        var queue = new Queue<List<CityNode>>();
        var visited = new HashSet<CityNode> { startNode };
        var visitedOrder = new List<CityNode>();

        queue.Enqueue([startNode]);

        while (queue.Count > 0)
        {
            var currentPath = queue.Dequeue();
            var currentNode = currentPath[^1];
            visitedOrder.Add(currentNode);

            if (currentNode == endNode)
            {
                return new RouteSearchResult(
                    currentPath,
                    visitedOrder,
                    "Iterativ (BFS mit Queue)",
                    "Arbeitet iterativ mit einer while-Schleife und Queue über node.Neighbors. Findet garantiert den Weg mit den wenigsten Schritten."
                );
            }

            foreach (var neighbor in currentNode.Neighbors)
            {
                if (visited.Add(neighbor))
                {
                    var nextPath = new List<CityNode>(currentPath) { neighbor };
                    queue.Enqueue(nextPath);
                }
            }
        }

        return new RouteSearchResult(
            [],
            visitedOrder,
            "Iterativ (BFS mit Queue)",
            "Kein Pfad zwischen diesen Knoten gefunden."
        );
    }

    // REKURSIVE SUCHE (DFS mit Backtracking direkt auf CityNode-Objekten)
    private static RouteSearchResult FindRouteRecursiveDfs(CityNode startNode, CityNode endNode)
    {
        var visited = new HashSet<CityNode>();
        var visitedOrder = new List<CityNode>();
        var path = new List<CityNode>();

        bool found = DfsStep(startNode, endNode, visited, visitedOrder, path);

        return new RouteSearchResult(
            found ? path : [],
            visitedOrder,
            "Rekursiv (DFS mit Backtracking)",
            "Ruft sich selbst rekursiv über node.Neighbors auf und geht erst tief in einen Zweig. Sackgassen werden per Backtracking verlassen."
        );
    }

    private static bool DfsStep(
        CityNode currentNode,
        CityNode endNode,
        HashSet<CityNode> visited,
        List<CityNode> visitedOrder,
        List<CityNode> path)
    {
        visited.Add(currentNode);
        visitedOrder.Add(currentNode);
        path.Add(currentNode);

        if (currentNode == endNode)
            return true;

        foreach (var neighbor in currentNode.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                if (DfsStep(neighbor, endNode, visited, visitedOrder, path))
                    return true;
            }
        }

        // Backtracking: Sackgasse -> Knoten wieder vom Pfad entfernen
        path.RemoveAt(path.Count - 1);
        return false;
    }

    public async ValueTask DisposeAsync()
    {
        await _driver.DisposeAsync();
    }
}
