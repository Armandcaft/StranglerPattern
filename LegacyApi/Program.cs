WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add logging
builder.Logging.AddConsole();

WebApplication app = builder.Build();

// Add logging middleware
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Legacy API request: {Method} {Path}", context.Request.Method, context.Request.Path);
    await next();
    logger.LogInformation("Legacy API response: {StatusCode}", context.Response.StatusCode);
});

app.MapGet("/legacy/hello", () => "Hello from Legacy API!");
app.MapGet("/legacy/sample", () => "Sample response from Legacy API!");

await app.RunAsync();
