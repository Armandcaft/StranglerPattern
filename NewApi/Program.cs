WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

app.MapGet("/new/hello", () => "Hello from New API!");

await app.RunAsync("http://localhost:5002");
