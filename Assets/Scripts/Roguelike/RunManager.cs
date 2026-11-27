using System;
using Truco.Core;

namespace Truco.Roguelike
{
    public enum RunState
    {
        Title,
        ShopPreMatch,
        InMatch,
        ShopPostMatch,
        GameOver,
        RunWon
    }

    public sealed class RunStats
    {
        public int MatchesWon { get; set; }
        public int HandsWon { get; set; }
        public int TrucosCalled { get; set; }
        public int CoinsEarned { get; set; }
        public int BluffsSucceeded { get; set; }
    }

    public sealed class RunManager
    {
        private readonly Random _rng;

        public int Coins { get; private set; }
        public int Lives { get; private set; }
        public int MaxLives { get; } = 3;

        public Deck PlayerDeck { get; private set; }
        public JokerManager JokerManager { get; private set; }
        public ShopSystem Shop { get; private set; }
        public RunStats Stats { get; private set; }

        public int CurrentRoundIndex { get; private set; }
        public bool FernetBuffActive { get; set; }
        public RunState State { get; set; } = RunState.Title;

        public RunManager(Random rng = null)
        {
            _rng = rng ?? new Random();
            Reset();
        }

        public double NextRandomDouble() => _rng.NextDouble();
        public Random Rng => _rng;

        public void Reset()
        {
            Coins = 15;
            Lives = MaxLives;
            PlayerDeck = new Deck();
            JokerManager = new JokerManager(5);
            Shop = new ShopSystem(this, _rng);
            CurrentRoundIndex = 0;
            FernetBuffActive = false;
            Stats = new RunStats { CoinsEarned = 15 };
            State = RunState.InMatch;
        }

        public RoundChallenge GetCurrentRound()
        {
            int idx = Math.Clamp(CurrentRoundIndex, 0, RivalConfig.Rounds.Count - 1);
            return RivalConfig.Rounds[idx];
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            Stats.CoinsEarned += amount;
        }

        public void SpendCoins(int amount)
        {
            if (amount <= 0) return;
            Coins = Math.Max(0, Coins - amount);
        }

        public void HealLife(int amount)
        {
            Lives = Math.Min(MaxLives, Lives + amount);
        }

        public (bool runWon, int rewardCoins) HandleMatchVictory()
        {
            Stats.MatchesWon++;
            var round = GetCurrentRound();
            AddCoins(round.RewardCoins);
            FernetBuffActive = false;

            if (CurrentRoundIndex >= RivalConfig.Rounds.Count - 1)
            {
                State = RunState.RunWon;
                return (true, round.RewardCoins);
            }

            Shop.Restock();
            State = RunState.ShopPostMatch;
            return (false, round.RewardCoins);
        }

        public (bool gameOver, int livesLeft) HandleMatchDefeat()
        {
            Lives--;
            FernetBuffActive = false;
            if (Lives <= 0)
            {
                State = RunState.GameOver;
                return (true, 0);
            }

            Shop.Restock();
            State = RunState.ShopPostMatch;
            return (false, Lives);
        }

        public void AdvanceToNextMatch()
        {
            if (CurrentRoundIndex < RivalConfig.Rounds.Count - 1)
            {
                CurrentRoundIndex++;
            }
            State = RunState.InMatch;
        }
    }
}
