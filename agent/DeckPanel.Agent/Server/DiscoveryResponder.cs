using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using DeckPanel.Core.State;

namespace DeckPanel.Agent.Server;

/// <summary>
/// Обнаружение агента в локальной сети. Нативная обёртка панели шлёт UDP-broadcast
/// "DECKPANEL_DISCOVER_V1" на порт обнаружения, агент отвечает JSON с именем и портом.
/// Браузерная панель этим не пользуется: ей адрес приходит через QR или вводится руками.
/// </summary>
public sealed class DiscoveryResponder : BackgroundService
{
    public const string Probe = "DECKPANEL_DISCOVER_V1";

    private readonly AgentState _state;
    private readonly ILogger<DiscoveryResponder> _log;

    public DiscoveryResponder(AgentState state, ILogger<DiscoveryResponder> log)
    {
        _state = state;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var port = _state.Config.DiscoveryPort;
        UdpClient udp;
        try
        {
            udp = new UdpClient(AddressFamily.InterNetwork);
            udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            udp.Client.Bind(new IPEndPoint(IPAddress.Any, port));
        }
        catch (SocketException ex)
        {
            _log.LogWarning("Обнаружение по UDP недоступно (порт {Port}): {Message}", port, ex.Message);
            return;
        }

        _log.LogInformation("UDP-обнаружение слушает порт {Port}", port);
        using (udp)
        {
            while (!ct.IsCancellationRequested)
            {
                UdpReceiveResult r;
                try { r = await udp.ReceiveAsync(ct); }
                catch (OperationCanceledException) { break; }
                catch (SocketException) { continue; }

                var text = Encoding.ASCII.GetString(r.Buffer).Trim();
                if (!string.Equals(text, Probe, StringComparison.Ordinal)) continue;

                var reply = JsonSerializer.SerializeToUtf8Bytes(new
                {
                    product = "deckpanel",
                    name = _state.Config.AgentName,
                    port = _state.Config.Port,
                    version = _state.Version,
                });
                try { await udp.SendAsync(reply, r.RemoteEndPoint, ct); }
                catch (SocketException ex) { _log.LogDebug("Ответ на обнаружение не ушёл: {Message}", ex.Message); }
            }
        }
    }
}
