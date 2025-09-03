WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

app.MapGet("/legacy/hello", () => "Hello from Legacy API!");

await app.RunAsync("http://localhost:5001");
