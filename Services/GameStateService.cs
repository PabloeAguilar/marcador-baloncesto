using Models;

namespace marcador_baloncesto.Services;

public sealed class GameStateService
{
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