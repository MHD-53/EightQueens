using EightQueens;
using Xunit;

namespace EightQueens.Tests;

public sealed class EightQueensSolverTests
{
    [Fact]
    public void FirstSolutionUsesExpectedRankAndFileOrder()
    {
        var placedQueens = new Dictionary<int, char>();
        QueenPosition[]? firstSolution = null;

        foreach (var step in new EightQueensSolver().Solve())
        {
            if (step.Type == EightQueensSolverStepType.Place)
            {
                placedQueens[step.Rank] = step.File;
            }
            else if (step.Type == EightQueensSolverStepType.Backtrack)
            {
                placedQueens.Remove(step.Rank);
            }
            else if (step.Type == EightQueensSolverStepType.Solution)
            {
                firstSolution = placedQueens
                    .OrderByDescending(queen => queen.Key)
                    .Select(queen => new QueenPosition(queen.Key, queen.Value))
                    .ToArray();
                break;
            }
        }

        var expected = new[]
        {
            new QueenPosition(8, 'a'),
            new QueenPosition(7, 'e'),
            new QueenPosition(6, 'h'),
            new QueenPosition(5, 'f'),
            new QueenPosition(4, 'c'),
            new QueenPosition(3, 'g'),
            new QueenPosition(2, 'b'),
            new QueenPosition(1, 'd')
        };

        Assert.Equal(expected, firstSolution);
    }

    [Fact]
    public void SolverFindsNinetyTwoSolutions()
    {
        var solutionCount = new EightQueensSolver()
            .Solve()
            .Count(step => step.Type == EightQueensSolverStepType.Solution);

        Assert.Equal(92, solutionCount);
    }

    [Fact]
    public void PrePlacedQueensRemainInEverySolution()
    {
        var placedQueens = new Dictionary<int, char>();
        var solutionCount = 0;

        foreach (var step in new EightQueensSolver().Solve([new QueenPosition(8, 'a')]))
        {
            if (step.Type == EightQueensSolverStepType.Place)
            {
                placedQueens[step.Rank] = step.File;
            }
            else if (step.Type == EightQueensSolverStepType.Backtrack)
            {
                placedQueens.Remove(step.Rank);
            }
            else if (step.Type == EightQueensSolverStepType.Solution)
            {
                Assert.Equal('a', placedQueens[8]);
                solutionCount++;
            }
        }

        Assert.True(solutionCount > 0);
    }

    [Fact]
    public void PrePlacedQueensInTopAndBottomRanksRemainFixed()
    {
        var topQueen = new QueenPosition(8, 'a');
        var bottomQueen = new QueenPosition(1, 'd');
        var steps = new EightQueensSolver().Solve([topQueen, bottomQueen]).ToArray();
        var solutions = steps.Where(step => step.Type == EightQueensSolverStepType.Solution).ToArray();

        Assert.NotEmpty(solutions);
        Assert.DoesNotContain(steps, step => step.Type == EightQueensSolverStepType.Backtrack
            && step.Rank is 8 or 1);
        Assert.Contains(steps, step => step.Type == EightQueensSolverStepType.Reject
            && step.CausedBy == topQueen);
        Assert.Contains(steps, step => step.Type == EightQueensSolverStepType.Reject
            && step.CausedBy == bottomQueen);
    }

    [Fact]
    public void NonAttackingPrePlacedQueensCanHaveNoSolution()
    {
        var prePlacedQueens = new[]
        {
            new QueenPosition(8, 'a'),
            new QueenPosition(7, 'c'),
            new QueenPosition(6, 'e'),
            new QueenPosition(5, 'g'),
            new QueenPosition(4, 'b')
        };

        var steps = new EightQueensSolver().Solve(prePlacedQueens).ToArray();

        Assert.Contains(steps, step => step.Type == EightQueensSolverStepType.NoSolution);
        Assert.DoesNotContain(steps, step => step.Type == EightQueensSolverStepType.Solution);
    }

    [Theory]
    [InlineData(4, 'a', QueenRejectionReason.Column)]
    [InlineData(1, 'h', QueenRejectionReason.Diagonal)]
    public void ConflictingPrePlacedQueensYieldRejectAndNoSolution(
        int secondRank,
        char secondFile,
        QueenRejectionReason expectedReason)
    {
        var steps = new EightQueensSolver()
            .Solve([new QueenPosition(8, 'a'), new QueenPosition(secondRank, secondFile)])
            .ToArray();

        var reject = Assert.Single(steps.Where(step => step.Type == EightQueensSolverStepType.Reject));
        Assert.Equal(expectedReason, reject.RejectionReason);
        Assert.Equal(new QueenPosition(8, 'a'), reject.CausedBy);
        Assert.Contains(steps, step => step.Type == EightQueensSolverStepType.NoSolution);
        Assert.DoesNotContain(steps, step => step.Type == EightQueensSolverStepType.Solution);
    }
}
