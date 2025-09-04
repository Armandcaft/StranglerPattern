namespace StranglerPatternTests;

public class RouteTests
{
    private readonly HttpClient _client;

    public RouteTests()
    {
        _client = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };
    }

    [Fact]
    public async Task Test_Legacy_Route()
    {
        var response = await _client.GetStringAsync("/legacy/hello");
        Assert.Equal("Hello from Legacy API!", response);
    }

    [Fact]
    public async Task Test_New_Route()
    {
        var response = await _client.GetStringAsync("/new/hello");
        Assert.Equal("Hello from New API!", response);
    }
}