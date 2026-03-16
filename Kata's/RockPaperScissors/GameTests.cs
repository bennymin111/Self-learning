using NUnit.Framework;

namespace RockPaperScissors;

[TestFixture]
public class GameTests
{
    private Game _game = new Game();

    // ── Draws ─────────────────────────────────────────────────────────────────

    [TestCase(Move.Rock,     Move.Rock)]
    [TestCase(Move.Paper,    Move.Paper)]
    [TestCase(Move.Scissors, Move.Scissors)]
    public void SameMove_ShouldReturnDraw(Move player1, Move player2)
    {
        var result = _game.Play(player1, player2);
        Assert.That(result, Is.EqualTo(Result.Draw));
    }

    // ── Player 1 wins ─────────────────────────────────────────────────────────

    [TestCase(Move.Rock,     Move.Scissors)]
    [TestCase(Move.Paper,    Move.Rock)]
    [TestCase(Move.Scissors, Move.Paper)]
    public void Player1WinningMove_ShouldReturnPlayer1Wins(Move player1, Move player2)
    {
        var result = _game.Play(player1, player2);
        Assert.That(result, Is.EqualTo(Result.Player1Wins));
    }

    // ── Player 2 wins ─────────────────────────────────────────────────────────

    [TestCase(Move.Scissors, Move.Rock)]
    [TestCase(Move.Rock,     Move.Paper)]
    [TestCase(Move.Paper,    Move.Scissors)]
    public void Player2WinningMove_ShouldReturnPlayer2Wins(Move player1, Move player2)
    {
        var result = _game.Play(player1, player2);
        Assert.That(result, Is.EqualTo(Result.Player2Wins));
    }
}
