using System;
using System.Collections.Generic;

namespace Truco.Core
{
    public enum EnvidoCallType
    {
        Envido,
        RealEnvido,
        Flor
    }

    public enum EnvidoResponseType
    {
        Quiero,
        NoQuiero,
        RealEnvido,
        Flor
    }

    public enum TrucoResponseType
    {
        Quiero,
        NoQuiero,
        Retruco,
        ValeCuatro
    }

    public struct OpponentPersonality
    {
        public string Name;
        public float BluffChance;
        public float Cautiousness;
        public float Aggression;
    }

    public sealed class OpponentAI
    {
        private readonly Random _rng;
        public OpponentPersonality Personality { get; set; }

        public OpponentAI(OpponentPersonality personality, Random rng = null)
        {
            Personality = personality;
            _rng = rng ?? new Random();
        }

        private double NextDouble() => _rng.NextDouble();

        public EnvidoResponseType RespondToEnvido(IReadOnlyList<Card> aiCards, EnvidoCallType callType)
        {
            EnvidoResult res = EnvidoEngine.CalculateHandEnvido(aiCards);
            if (res.IsFlor) return EnvidoResponseType.Flor;

            if (res.Points >= 30)
            {
                if (Personality.Aggression > 0.6f && NextDouble() < 0.4 && callType == EnvidoCallType.Envido)
                    return EnvidoResponseType.RealEnvido;
                return EnvidoResponseType.Quiero;
            }

            if (res.Points >= 27)
                return NextDouble() < (0.7 + Personality.Aggression * 0.25) ? EnvidoResponseType.Quiero : EnvidoResponseType.NoQuiero;

            if (res.Points >= 24)
                return NextDouble() < (0.35 + Personality.Aggression * 0.2) ? EnvidoResponseType.Quiero : EnvidoResponseType.NoQuiero;

            if (NextDouble() < Personality.BluffChance * 0.5)
                return EnvidoResponseType.Quiero;

            return EnvidoResponseType.NoQuiero;
        }

        public EnvidoCallType? ShouldInitiateEnvido(IReadOnlyList<Card> aiCards, int trickIndex)
        {
            if (trickIndex != 0) return null;
            EnvidoResult res = EnvidoEngine.CalculateHandEnvido(aiCards);

            if (res.IsFlor) return EnvidoCallType.Flor;
            if (res.Points >= 28 && NextDouble() < (0.7 + Personality.Aggression * 0.2))
            {
                if (res.Points >= 31 && Personality.Aggression > 0.6f && NextDouble() < 0.3)
                    return EnvidoCallType.RealEnvido;
                return EnvidoCallType.Envido;
            }

            if (NextDouble() < Personality.BluffChance * 0.4)
                return EnvidoCallType.Envido;

            return null;
        }

        public TrucoResponseType RespondToTruco(IReadOnlyList<Card> remainingCards, TrucoEngine engine, TrucoModifiers playerModifiers = null)
        {
            PendingBet bet = engine.BetPending;
            if (bet == null) return TrucoResponseType.Quiero;

            float fearModifier = (playerModifiers != null && playerModifiers.JokerGritoPorteno) ? 0.30f : 0f;

            int maxPower = 0;
            float sumPower = 0f;
            var ctx = new TrickContext(engine.CurrentTrick);
            for (int i = 0; i < remainingCards.Count; i++)
            {
                int p = remainingCards[i].GetEffectiveTrucoPower(ctx);
                if (p > maxPower) maxPower = p;
                sumPower += p;
            }
            float avgPower = remainingCards.Count > 0 ? sumPower / remainingCards.Count : 0f;

            bool hasMonster = maxPower >= 11;
            bool hasGoodCard = maxPower >= 9;

            int myWins = 0, playerWins = 0;
            for (int i = 0; i < 3; i++)
            {
                if (engine.Tricks[i].Winner == TrickWinner.Opponent) myWins++;
                else if (engine.Tricks[i].Winner == TrickWinner.Player) playerWins++;
            }

            float acceptScore = (avgPower / 14f) * 0.6f + (hasMonster ? 0.4f : 0f) + (myWins > playerWins ? 0.3f : 0f);
            acceptScore -= (Personality.Cautiousness * 0.3f + fearModifier);

            if (bet.Level == BetLevel.Truco)
            {
                if (hasMonster && Personality.Aggression > 0.5f && NextDouble() < 0.4)
                    return TrucoResponseType.Retruco;

                if (acceptScore >= 0.4f || hasGoodCard || NextDouble() < Personality.BluffChance)
                    return TrucoResponseType.Quiero;

                return TrucoResponseType.NoQuiero;
            }

            if (bet.Level == BetLevel.Retruco)
            {
                if (hasMonster && Personality.Aggression > 0.7f && NextDouble() < 0.3)
                    return TrucoResponseType.ValeCuatro;

                return (hasMonster || acceptScore >= 0.65f) ? TrucoResponseType.Quiero : TrucoResponseType.NoQuiero;
            }

            if (bet.Level == BetLevel.ValeCuatro)
            {
                return (hasMonster && acceptScore >= 0.75f) ? TrucoResponseType.Quiero : TrucoResponseType.NoQuiero;
            }

            return TrucoResponseType.Quiero;
        }

        public BetLevel? ShouldProposeTruco(IReadOnlyList<Card> remainingCards, TrucoEngine engine)
        {
            if (engine.BetPending != null || engine.HandFinished) return null;
            if (engine.LastBettor == Side.Opponent) return null;

            BetLevel? nextBet = BetLevelInfo.GetNextBet(engine.CurrentBet);
            if (!nextBet.HasValue) return null;

            int maxPower = 0;
            var ctx = new TrickContext(engine.CurrentTrick);
            for (int i = 0; i < remainingCards.Count; i++)
            {
                int p = remainingCards[i].GetEffectiveTrucoPower(ctx);
                if (p > maxPower) maxPower = p;
            }

            int myWins = 0;
            for (int i = 0; i < 3; i++)
            {
                if (engine.Tricks[i].Winner == TrickWinner.Opponent) myWins++;
            }

            if (myWins == 1 && maxPower >= 8 && NextDouble() < (0.6 + Personality.Aggression * 0.3))
                return nextBet;

            if (maxPower >= 13 && NextDouble() < (0.7 + Personality.Aggression * 0.2))
                return nextBet;

            if (NextDouble() < Personality.BluffChance * 0.35)
                return nextBet;

            return null;
        }

        public Card ChooseCardToPlay(IReadOnlyList<Card> remainingCards, Card playerCardOnTable, TrucoEngine engine)
        {
            if (remainingCards.Count == 1) return remainingCards[0];

            var ctx = new TrickContext(engine.CurrentTrick);
            var sorted = new List<(Card card, int power)>(remainingCards.Count);
            for (int i = 0; i < remainingCards.Count; i++)
            {
                sorted.Add((remainingCards[i], remainingCards[i].GetEffectiveTrucoPower(ctx)));
            }
            sorted.Sort((a, b) => a.power.CompareTo(b.power));

            if (playerCardOnTable != null)
            {
                int pPower = playerCardOnTable.GetEffectiveTrucoPower(ctx);
                for (int i = 0; i < sorted.Count; i++)
                {
                    if (sorted[i].power > pPower) return sorted[i].card;
                }

                if (engine.CurrentTrick == 0 && sorted[sorted.Count - 1].power >= 10)
                {
                    for (int i = 0; i < sorted.Count; i++)
                    {
                        if (sorted[i].power == pPower) return sorted[i].card;
                    }
                }

                return sorted[0].card;
            }

            if (engine.CurrentTrick == 0)
            {
                for (int i = 0; i < sorted.Count; i++)
                {
                    if (sorted[i].power >= 8 && sorted[i].power <= 10 && NextDouble() < 0.7)
                        return sorted[i].card;
                }
                return sorted[0].card;
            }

            if (engine.CurrentTrick == 1)
            {
                if (engine.Tricks[0].Winner == TrickWinner.Opponent)
                    return sorted[sorted.Count - 1].card;
                return sorted[0].card;
            }

            return sorted[sorted.Count - 1].card;
        }
    }
}
