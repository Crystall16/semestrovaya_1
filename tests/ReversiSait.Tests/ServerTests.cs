using System.Net;
using System.Net.Sockets;
using ReversiSait.Framework.Handlers;
using ReversiSait.Framework.Http;

namespace ReversiSait.Tests;

public class ServerTests
{
    [Fact]
    public void RouterMatchesParameters()
    {
        var values = new Dictionary<string, string>();
        Assert.True(Router.TryMatch("game/{id}/move", "game/15/move", values));
        Assert.Equal("15", values["id"]);
        Assert.False(Router.TryMatch("game/{id}/move", "game/15", values));
        Assert.False(Router.TryMatch("docs", "game", values));
        Assert.True(Router.TryMatch("", "", values));
    }

    [Fact]
    public void AllControllerRoutesAreFound()
    {
        var handler = new ControllerHandler(typeof(ReversiSait.Controllers.HomeController).Assembly);
        Assert.Contains(handler.Routes, r => r.Method == "POST" && r.Template == "game/{code}/move");
        Assert.Contains(handler.Routes, r => r.Method == "GET" && r.Template == "");
    }

    private static void Sample(int id, string name) { }

    [Fact]
    public void BadIntParameter_Gives400()
    {
        var parameters = typeof(ServerTests).GetMethod(nameof(Sample),
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetParameters();
        var ok = ControllerHandler.BindArguments(parameters, new() { ["id"] = "5" });
        Assert.Equal(5, ok[0]);
        Assert.Equal("", ok[1]);

        var ex = Assert.Throws<HttpException>(() => ControllerHandler.BindArguments(parameters, new() { ["id"] = "abc" }));
        Assert.Equal(400, ex.StatusCode);
    }

    private class FailingHandler : Handler
    {
        public override Task HandleRequest(HttpListenerContext context) => throw new InvalidOperationException("boom");
    }

    [Fact]
    public async Task ServerShowsErrorPage_AndKeepsWorking()
    {
        int port = FreePort();
        var server = new HttpServer($"http://localhost:{port}/", new FailingHandler());
        _ = server.RunAsync();
        using var client = new HttpClient();

        for (int i = 0; i < 2; i++)
        {
            var response = await client.GetAsync($"http://localhost:{port}/any");
            string html = await response.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Contains("href=\"/\"", html);
        }
        server.Stop();
    }

    [Fact]
    public async Task UnknownPage_Gives404()
    {
        int port = FreePort();
        var server = new HttpServer($"http://localhost:{port}/", new NotFoundHandler());
        _ = server.RunAsync();
        using var client = new HttpClient();
        var response = await client.GetAsync($"http://localhost:{port}/nope");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        server.Stop();
    }

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
