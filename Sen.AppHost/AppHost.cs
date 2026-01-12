var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache")
                    .WithRedisCommander()
;

var apiService = builder.AddProject<Projects.Sen_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.Sen_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();