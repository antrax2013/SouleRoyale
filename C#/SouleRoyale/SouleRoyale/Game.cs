using Newtonsoft.Json;
using SouleRoyale.Move;
using System.Diagnostics;

namespace SouleRoyale;


public enum TeamsKey
{
    Team1,
    Team2
}

public sealed class Game
{
    internal sealed record Team(List<Player> Players);
    internal sealed record Sequence(Team Team, string[] Actions);
    internal sealed record Instruction(Player Player, string Action);

    public readonly int MaxNumberOfTurn = 7;
    private readonly int _areaGameNumberOfLine = 3;
    private readonly int _numberOfPlayers = 11;
    private readonly int _numberOfLifePointsByPlayer = 4;

    public int NumberOfTurn { get; private set; } = 0;

    internal Dictionary<TeamsKey, Team> Teams { get; private set; } = [];
    internal Soule Soule;

    internal TeamsKey? Winner { get; private set; } = null;

    internal bool IsOver => Winner != null || NumberOfTurn == MaxNumberOfTurn;
    private bool IsGoal => Math.Abs(Soule.Position) == _areaGameNumberOfLine;

    public Game()
    {
        Teams.Add(TeamsKey.Team1, BuildTeam(TeamsKey.Team1, new MovePlayer(_areaGameNumberOfLine)));
        Teams.Add(TeamsKey.Team2, BuildTeam(TeamsKey.Team2, new MirrorMovePlayer(_areaGameNumberOfLine)));
        Soule = new Soule();
    }

    private Team BuildTeam(TeamsKey teamsKey, IMovePlayer move)
    {
        List<Player> Players = new(_numberOfPlayers);
        for (int i = 0; i < _numberOfPlayers; i++)
            Players.Add(new Player(move, _numberOfLifePointsByPlayer, i + 1, teamsKey));

        return new(Players);
    }

    public void InitializePositions(string instructions, TeamsKey teamKey)
    {
        int[] positions = instructions.Split(' ').Select(i => Convert.ToInt32(i)).ToArray();
        var players = Teams[teamKey].Players;

        for (int i = 0; i < positions.Length; i++)
        {
            int value = positions[i];

            if (value < 1 || value > 3)
                throw new InvalidOperationException($"The initial player position must beetween 1 and 3, current value: {value} is wrong.");

            Player player = players[i];
            player.Position = IsFirstTeamPlayer(player) ? -value : value;
        }
    }

    private static bool IsFirstTeamPlayer(Player player) => player.Team == TeamsKey.Team1;

    private Player GetPlayer(int playerIndex, TeamsKey targetedTeam)
    {
        return Teams[targetedTeam].Players[playerIndex];
    }

    private void HandleMoveForward(Player player)
    {
        MoveFoward(player);
        if (IsGoal)
            Winner = player.Team;
    }

    private static void HandleMoveBack(Player player)
    {
        player.MoveBack();
    }

    private void HandleHit(Instruction instruction)
    {
        Player player = instruction.Player;
        string action = instruction.Action;

        int targetedPlayerIndex = Convert.ToInt32(action) - 1;
        TeamsKey targetedTeam = player.Team == TeamsKey.Team1 ? TeamsKey.Team2 : TeamsKey.Team1;
        Hit(player, GetPlayer(targetedPlayerIndex, targetedTeam));
    }

    private void ApplyInstruction(Instruction instruction)
    {
        Player player = instruction.Player;
        string action = instruction.Action;

        if (player.IsKo || IsOver)
            return;

        switch (action.ToLower())
        {
            case "+":
                HandleMoveForward(player);
                break;
            case "-":
                HandleMoveBack(player);
                break;
            case "0":
            case "x":
                break;
            default:
                HandleHit(instruction);
                break;
        }
    }

    private static void Hit(Player player, Player targetedPlayer)
    {
        if (player.Position == targetedPlayer.Position && !targetedPlayer.IsKo)
            targetedPlayer.LifePoints--;
    }

    private void MoveFoward(Player player)
    {
        player.MoveFoward();
        MoveSouleIfNeeded(player.Position, IsFirstTeamPlayer(player) ? 1 : -1);
    }

    private void MoveSouleIfNeeded(int playerPosition, int delta)
    {
        if (Soule.Position == playerPosition)
            Soule.Position += delta;
    }

    internal void ReadInsturctions(string item1, string item2)
    {
        if (IsOver)
            return;

        int turnToPlay = NumberOfTurn + 1;
        Sequence seqTeam1 = new(Teams[TeamsKey.Team1], item1.Split(' '));
        Sequence seqTeam2 = new(Teams[TeamsKey.Team2], item2.Split(' '));
        var (active, passive) = GetTeams(turnToPlay, seqTeam1, seqTeam2);

        for (int playerIndex = 0; playerIndex < _numberOfPlayers && !IsOver; playerIndex++)
        {
            Instruction i = new(active.Team.Players[playerIndex], active.Actions[playerIndex]);
            ApplyInstruction(i);
            i = new(passive.Team.Players[playerIndex], passive.Actions[playerIndex]);
            ApplyInstruction(i);
        }

        NumberOfTurn = turnToPlay;

        Debug.WriteLine($"Round: {NumberOfTurn} Soule: {Soule.Position}");
        Debug.WriteLine(JsonConvert.SerializeObject(Teams[TeamsKey.Team1].Players.Select(p => new { p.Number, p.Position, p.LifePoints })));
        Debug.WriteLine(JsonConvert.SerializeObject(Teams[TeamsKey.Team2].Players.Select(p => new { p.Number, p.Position, p.LifePoints })));

        if (Winner != null)
            Debug.WriteLine($"The winner is: {Winner} !!!");

        else if (IsOver)
            Debug.WriteLine($"Equality, the game is over.");

        static (Sequence active, Sequence passive) GetTeams(int currentTurnNumber, Sequence team1, Sequence team2)
        {
            bool team1HasInitiative = currentTurnNumber % 2 == 1;

            return team1HasInitiative ? (team1, team2) : (team2, team1);
        }
    }
}
