using System.Net;
using DeckPanel.Core.State;

namespace DeckPanel.Agent.Server;

internal static class Endpoints
{
    public static void MapAgentEndpoints(this WebApplication app)
    {
        var state = app.Services.GetRequiredService<AgentState>();
        var hub = app.Services.GetRequiredService<WsHub>();

        // Информация об агенте без секретов. Панель использует её для проверки адреса.
        app.MapGet("/api/info", () => Results.Json(new
        {
            name = state.Config.AgentName,
            version = state.Version,
            port = state.Config.Port,
            product = "deckpanel",
        }));

        app.Map("/ws", async ctx =>
        {
            if (!ctx.WebSockets.IsWebSocketRequest)
            {
                ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                await ctx.Response.WriteAsync("WebSocket endpoint");
                return;
            }
            using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
            var remote = ctx.Connection.RemoteIpAddress ?? IPAddress.Loopback;
            await hub.HandleAsync(socket, remote, ctx.RequestAborted);
        });

        // Собранная панель из wwwroot. Если её нет, показываем подсказку.
        if (Directory.Exists(app.Environment.WebRootPath))
        {
            app.UseDefaultFiles();
            app.UseStaticFiles();
            // SPA fallback: любые пути без расширения отдают index.html
            app.MapFallbackToFile("index.html");
        }
        else
        {
            app.MapGet("/", () => Results.Text(
                "DeckPanel Agent работает. Панель не собрана: выполните `npm run build` в папке panel.",
                "text/plain; charset=utf-8"));
        }
    }
}
