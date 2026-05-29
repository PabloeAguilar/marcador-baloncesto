using Microsoft.AspNetCore.SignalR;

namespace marcador_baloncesto.Hubs;

public class ScoreHub : Hub
{
    public async Task SendScoreUpdate(string gameId, string homeTeam, int homeScore, string awayTeam, int awayScore)
    {
        await Clients.All.SendAsync("ReceiveScoreUpdate", gameId, homeTeam, homeScore, awayTeam, awayScore);
    }
}