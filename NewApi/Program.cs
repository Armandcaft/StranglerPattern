WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add logging
builder.Logging.AddConsole();

WebApplication app = builder.Build();

// Add logging middleware
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("New API request: {Method} {Path}", context.Request.Method, context.Request.Path);
    await next();
    logger.LogInformation("New API response: {StatusCode}", context.Response.StatusCode);
});

app.MapGet("/new/hello", () => "Hello from New API!");
app.MapGet("/new/sample", () => "Enhanced sample response from New API!");

await app.RunAsync();
