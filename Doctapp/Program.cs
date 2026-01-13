using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using MongoDB.Driver;
using StackExchange.Redis;
using Cassandra;
using Neo4j.Driver;

var builder = WebApplication.CreateBuilder(args);

// =================================================================================
// 1. CONFIGURATION SQL SERVER (Entity Framework Core)
// =================================================================================
// Récupère la chaîne de connexion "DefaultConnection" depuis appsettings.json
var sqlConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Enregistre le DbContext pour qu'il soit injectable dans les contrôleurs
builder.Services.AddDbContext<DoctAppDbContext>(options =>
    options.UseSqlServer(sqlConnectionString));

// =================================================================================
// 2. CONFIGURATION MONGODB (Documents : Dossiers Médicaux, Téléconsultations)
// =================================================================================
// Enregistre le client MongoDB en tant que Singleton (une seule instance pour toute l'app)
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var mongoConnString = builder.Configuration.GetConnectionString("MongoDbConnection");
    return new MongoClient(mongoConnString);
});

// Enregistre la base de données spécifique pour faciliter l'accès
builder.Services.AddScoped<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var dbName = builder.Configuration.GetConnectionString("MongoDbName");
    return client.GetDatabase(dbName);
});

// =================================================================================
// 3. CONFIGURATION REDIS (Cache : Planning, Sessions)
// =================================================================================
// Enregistre le multiplexer Redis (l'objet qui gère la connexion)
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var redisConnString = builder.Configuration.GetConnectionString("RedisConnection");
    // Configuration pour Docker : on permet l'administration pour éviter certaines erreurs de timeout
    var configuration = ConfigurationOptions.Parse(redisConnString);
    configuration.AbortOnConnectFail = false;
    return ConnectionMultiplexer.Connect(configuration);
});

// =================================================================================
// 4. CONFIGURATION CASSANDRA (Logs : Mouvements, Notifications)
// =================================================================================
// Cassandra nécessite un "Cluster" et une "Session"
builder.Services.AddSingleton<Cassandra.ISession>(sp =>
{
    var contactPoint = builder.Configuration.GetConnectionString("CassandraContactPoint");
    var keyspace = builder.Configuration.GetConnectionString("CassandraKeyspace");

    // Création du cluster pointant vers le conteneur Docker
    var cluster = Cluster.Builder()
        .AddContactPoint(contactPoint)
        .Build();

    // On connecte la session (et on crée le Keyspace s'il n'existe pas - logique simple ici)
    // Note: En prod, le keyspace est souvent créé par script externe
    var session = cluster.Connect();
    session.Execute($"CREATE KEYSPACE IF NOT EXISTS {keyspace} WITH replication = {{'class': 'SimpleStrategy', 'replication_factor': '1'}}");
    session.Execute($"USE {keyspace}");

    return session;
});

// =================================================================================
// 5. CONFIGURATION NEO4J (Graphes : Relations complexes)
// =================================================================================
builder.Services.AddSingleton<IDriver>(sp =>
{
    var uri = builder.Configuration.GetConnectionString("Neo4jUri");
    var user = builder.Configuration.GetConnectionString("Neo4jUser");
    var password = builder.Configuration.GetConnectionString("Neo4jPassword");

    return GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
});

// =================================================================================
// CONFIGURATION STANDARD ASP.NET CORE
// =================================================================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Gestion des CORS (Pour autoriser le Frontend React à nous parler)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000") // Adresse standard React
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// AJOUTER CECI : Configuration du Cache Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    // On récupère la connexion depuis appsettings.json (localhost:6379)
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
    options.InstanceName = "DoctApp_"; // Préfixe pour reconnaître vos clés
});
var app = builder.Build();

// --- PIPELINE HTTP ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();