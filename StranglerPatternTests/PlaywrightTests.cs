using Microsoft.Playwright;

namespace StranglerPatternTests;

public class PlaywrightTests : IAsyncLifetime
{
    private IPlaywright _playwright;
    private IAPIRequestContext _request;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _request = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = "http://localhost:5000"
        });
    }

    public async Task DisposeAsync()
    {
        await _request.DisposeAsync();
        _playwright.Dispose();
    }

    [Fact]
    public async Task Test_Gateway_Legacy_Hello()
    {
        var response = await _request.GetAsync("/legacy/hello");
        Assert.Equal(200, response.Status);
        var text = await response.TextAsync();
        Assert.Equal("Hello from Legacy API!", text);
    }

    [Fact]
    public async Task Test_Gateway_New_Hello()
    {
        var response = await _request.GetAsync("/new/hello");
        Assert.Equal(200, response.Status);
        var text = await response.TextAsync();
        Assert.Equal("Hello from New API!", text);
    }

    [Fact]
    public async Task Test_Gateway_Legacy_Sample()
    {
        var response = await _request.GetAsync("/legacy/sample");
        Assert.Equal(200, response.Status);
        var text = await response.TextAsync();
        Assert.Equal("Sample response from Legacy API!", text);
    }

    [Fact]
    public async Task Test_Gateway_New_Sample()
    {
        var response = await _request.GetAsync("/new/sample");
        Assert.Equal(200, response.Status);
        var text = await response.TextAsync();
        Assert.Equal("Enhanced sample response from New API!", text);
    }
}