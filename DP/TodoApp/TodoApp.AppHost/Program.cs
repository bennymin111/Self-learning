var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithLifetime(ContainerLifetime.Persistent) // Keeps data between restarts
    .WithDataVolume();

var database = sqlServer.AddDatabase("TodoApp");

var appConfig = builder.AddAzureAppConfiguration("config").RunAsEmulator(
    container =>
    {
        container.WithDataVolume();
    }
    );

var api = builder.AddProject<Projects.TodoApp_WebAPI>("todoapp-webapi")
    .WithReference(appConfig)
    .WaitFor(appConfig)
    .WithReference(database)
    .WaitFor(database);

builder.AddNpmApp(name: "todoapp-front-end",
                  workingDirectory: "../todo-app-frontend",
                  scriptName: "start")
       .WithReference(api)
       .WithEndpoint(port: 8090, targetPort: 3000, scheme: "http", env: "VITE_PORT")
       .WithExternalHttpEndpoints()
       .WithHttpHealthCheck("/")
       .WithNpmPackageInstallation()
       .WaitFor(api);

builder.Build().Run();
