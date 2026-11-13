// "neo4j://" oder "bolt://" funktioniert für lokale Docker-Container
var uri = "neo4j://localhost:7687"; 

// Standardmäßig ist der User "neo4j". Das Passwort hast du beim Container-Start festgelegt.
var user = "neo4j";
var password = "insy1234";

using var driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));