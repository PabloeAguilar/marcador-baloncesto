using Models;

namespace marcador_baloncesto.Services;

public sealed class GameStateService
{
    private const int MaxGames = 50;
    private readonly List<Game> _games = new();

    public event Action? Changed;

    public IReadOnlyList<Game> Games => _games;

    public int GetNextGameId()
    {
        return _games.Count == 0 ? 1 : _games.Max(game => game.Id) + 1;
    }

    public void AddGame(Game game)
    {
        _games.Add(game);

        if (_games.Count > MaxGames)
        {
            var gamesToRemove = _games.Count - MaxGames;
            _games.RemoveRange(0, gamesToRemove);
        }

        Changed?.Invoke();
    }

    public void RemoveGame(Game game)
    {
        _games.Remove(game);
        Changed?.Invoke();
    }

    public void NotifyChanged()
    {
        Changed?.Invoke();
    }
}