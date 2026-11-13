using System;
using System.Linq;
using System.Threading.Tasks;
using Neo4j.Driver;

class Program
{
    static async Task Main(string[] args)
    {
        var uri = "neo4j://localhost:7687"; 
        var user = "neo4j";
        var password = "insy1234";

        // 1. Treiber instanziieren
        await using var driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
        
        // 2. Asynchrone Session öffnen
        await using var session = driver.AsyncSession();

        // 3. Städte und Route erstellen (Schreibvorgang)
        var createQuery = @"
            MERGE (graz:Stadt {name: 'Graz'})
            MERGE (linz:Stadt {name: 'Linz'})
            MERGE (wien:Stadt {name: 'Wien'})
            MERGE (graz)-[:ROUTE_NACH]->(linz)
            MERGE (linz)-[:ROUTE_NACH]->(wien)";
            
        await session.RunAsync(createQuery);
        Console.WriteLine("Route wurde erfolgreich in der Datenbank erstellt.");

        // 4. Pfad abfragen (Lesevorgang)
        var readQuery = @"
            MATCH pfad = (start:Stadt {name: 'Graz'})-[:ROUTE_NACH*]->(ziel:Stadt {name: 'Wien'})
            RETURN nodes(pfad) AS staedte";

        var result = await session.RunAsync(readQuery);

        // 5. Ergebnis formatieren und in der Konsole ausgeben
        await result.ForEachAsync(record =>
        {
            // Die Knoten aus dem Record als Liste von INode auslesen
            var nodes = record["staedte"].As<System.Collections.Generic.List<INode>>();
            
            // Das Attribut 'name' aus jedem Knoten extrahieren
            var cityNames = nodes.Select(node => node["name"].As<string>());
            
            Console.WriteLine("Gefundene Route: " + string.Join(" -> ", cityNames));
        });
    }
}