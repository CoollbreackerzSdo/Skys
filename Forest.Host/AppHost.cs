using Forest.Host;

var builder = DistributedApplication.CreateBuilder(args);

var bearerKey = builder.AddParameter("BearerKey", true);
var accessKey = builder.AddParameter("AccessKey", true);
var secretKey = builder.AddParameter("SecretKey", true);
var pgUser = builder.AddParameter("PGUSER", true);
var pgPass = builder.AddParameter("PGPASS", true);
var stripeSecret = builder.AddParameter("StripeS", true);
var stripeWebhookSecret = builder.AddParameter("StripeWebhookSecret", true);

var postgres = builder.AddPostgres("forest-database", pgUser, pgPass)
    .WithImageTag("19.0-alpine3.24")
    .WithVolume("forest", "/var/lib/postgres")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin(op => op.WithLifetime(ContainerLifetime.Persistent).WithHttpEndpoint(7001).WithImageTag("9.18"), "forest-pg")
    .WithEndpoint(7000);

var database = postgres.AddDatabase("MinusForm");

var cache = builder.AddRedis("forest-cache")
    .WithVolume("forest", "/data")
    .WithImageTag("8.12.0-alpine")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithEndpoint(7002);

var rustfs = builder.AddRustfs("forest-s3", accessKey, secretKey, 7003, 7004)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithVolume("forest", "/data");

var api = builder.AddDotnetProject("forest-server", "../Forest.Minimal/Forest.Minimal.csproj")
    .WithEnvironment("BEARER_KEY", bearerKey)
    .WithEnvironment("RUSTFS_ACCESS_KEY", accessKey)
    .WithEnvironment("RUSTFS_SECRET_KEY", secretKey)
    .WithEnvironment("RUSTFS_SERVICE_URL", "http://localhost:7003")
    .WithEnvironment("RUSTFS_REGION", "us-east-1")
    .WithEnvironment("STRIPE_SECRET_KEY", stripeSecret)
    .WithEnvironment("STRIPE_WEBHOOK_SECRET", stripeWebhookSecret)
    .WithReference(cache)
    .WithReference(rustfs)
    .WithReference(database)
    .WaitFor(cache)
    .WaitFor(database)
    .WaitFor(rustfs)
    .WithHttpEndpoint(7010)
    .WithHttpsEndpoint(7011);

builder.AddViteApp("skys", "../Skys", "dev")
    .WithBun()
    .WithReference(api)
    .WaitFor(api)
    .WithEnvironment("SKYS_API_TARGET", api.GetEndpoint("https"))
    .WithEndpoint("http", endpoint => endpoint.Port = 4321);

builder.Build().Run();