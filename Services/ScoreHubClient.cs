using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace marcador_baloncesto.Services;

public sealed class ScoreUpdate
{
    public required string GameId { get; init; }
    public required string HomeTeam { get; init; }
    public int HomeScore { get; init; }
    public required string AwayTeam { get; init; }
    public int AwayScore { get; init; }
}

public sealed class ScoreHubClient : IAsyncDisposable
{
    private readonly NavigationManager _navigationManager;
    private HubConnection? _hubConnection;

    public event Action<ScoreUpdate>? ScoreUpdated;
    public event Action<HubConnectionState>? ConnectionStateChanged;

    public HubConnectionState ConnectionState { get; private set; } = HubConnectionState.Disconnected;

    public ScoreHubClient(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    public async Task StartAsync()
    {
        if (_hubConnection is null)
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl(_navigationManager.ToAbsoluteUri("/hubs/score"))
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.Reconnecting += _ =>
            {
                SetConnectionState(HubConnectionState.Reconnecting);
                return Task.CompletedTask;
            };

            _hubConnection.Reconnected += _ =>
            {
                SetConnectionState(HubConnectionState.Connected);
                return Task.CompletedTask;
            };

            _hubConnection.Closed += _ =>
            {
                SetConnectionState(HubConnectionState.Disconnected);
                return Task.CompletedTask;
            };

            _hubConnection.On<string, string, int, string, int>(
                "ReceiveScoreUpdate",
                (gameId, homeTeam, homeScore, awayTeam, awayScore) =>
                {
                    ScoreUpdated?.Invoke(new ScoreUpdate
                    {
                        GameId = gameId,
                        HomeTeam = homeTeam,
                        HomeScore = homeScore,
                        AwayTeam = awayTeam,
                        AwayScore = awayScore
                    });
                });
        }

        if (_hubConnection.State == HubConnectionState.Disconnected)
        {
            SetConnectionState(HubConnectionState.Connecting);
            await _hubConnection.StartAsync();
            SetConnectionState(HubConnectionState.Connected);
        }
        else
        {
            SetConnectionState(_hubConnection.State);
        }
    }

    public async Task SendScoreUpdateAsync(string gameId, string homeTeam, int homeScore, string awayTeam, int awayScore)
    {
        await StartAsync();

        if (_hubConnection is null)
        {
            return;
        }

        await _hubConnection.SendAsync("SendScoreUpdate", gameId, homeTeam, homeScore, awayTeam, awayScore);
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection is not null)
        {
            await _hubConnection.DisposeAsync();
        }

        SetConnectionState(HubConnectionState.Disconnected);
    }

    private void SetConnectionState(HubConnectionState state)
    {
        if (ConnectionState == state)
        {
            return;
        }

        ConnectionState = state;
        ConnectionStateChanged?.Invoke(ConnectionState);
    }
}