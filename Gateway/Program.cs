WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add YARP reverse proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

WebApplication app = builder.Build();

// Map reverse proxy
app.MapReverseProxy();

await app.RunAsync("http://localhost:5000");
