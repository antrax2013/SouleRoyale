namespace SouleRoyale.Tests.Helpers;

internal sealed class GameState()
{
    private PlayerState[] _playerStates = [];

    public PlayerState[] State
    {
        get => _playerStates;
    }

    public void SaveState(Game game)
    {
        _playerStates = GetPlayerStates(game);
    }

    private static PlayerState[] GetPlayerStates(Game game) => [..
            game.Teams.Values
                .SelectMany(team => team.Players)
                .Select(player => new PlayerState(player.Position, player.LifePoints))
    ];

    public bool Equals(GameState other)
    {
        return _playerStates.SequenceEqual(other._playerStates);
    }
}
