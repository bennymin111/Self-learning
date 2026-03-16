namespace RockPaperScissors;

public enum Move { Rock, Paper, Scissors }

public enum Result { Player1Wins, Player2Wins, Draw }

public class Game
{
    public Result Play(Move player1, Move player2)
    {
        if (player1 == player2)
            return Result.Draw;

        return Beats(player1, player2)
            ? Result.Player1Wins
            : Result.Player2Wins;
    }

    private static bool Beats(Move attacker, Move defender) => attacker switch
    {
        Move.Rock     => defender == Move.Scissors,
        Move.Paper    => defender == Move.Rock,
        Move.Scissors => defender == Move.Paper,
        _             => false
    };
}
