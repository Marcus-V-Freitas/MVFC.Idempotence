var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("idempotency-cache");

builder.AddDotnetProject("api", "../MVFC.Idempotence.Playground.Api/MVFC.Idempotence.Playground.Api.csproj")
       .WithReference(redis)
       .WaitFor(redis);

await builder.Build().RunAsync().ConfigureAwait(false);
