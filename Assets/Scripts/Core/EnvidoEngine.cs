using System.Collections.Generic;

namespace Truco.Core
{
    public readonly struct EnvidoResult
    {
        public int Points { get; }
        public Suit? BestSuit { get; }
        public bool IsFlor { get; }
        public string Details { get; }

        public EnvidoResult(int points, Suit? bestSuit, bool isFlor, string details)
        {
            Points = points;
            BestSuit = bestSuit;
            IsFlor = isFlor;
            Details = details;
        }
    }

    public readonly struct EnvidoContestResult
    {
        public Side Winner { get; }
        public string Reason { get; }

        public EnvidoContestResult(Side winner, string reason)
        {
            Winner = winner;
            Reason = reason;
        }
    }

    public static class EnvidoEngine
    {
        public static EnvidoResult CalculateHandEnvido(IReadOnlyList<Card> cards, TrucoModifiers modifiers = null)
        {
            if (cards == null || cards.Count == 0)
            {
                return new EnvidoResult(0, null, false, "Sem cartas");
            }

            var suitsMap = new Dictionary<Suit, List<Card>>(4);
            for (int i = 0; i < cards.Count; i++)
            {
                Card card = cards[i];
                if (card == null) continue;
                if (!suitsMap.TryGetValue(card.Suit, out var group))
                {
                    group = new List<Card>(3);
                    suitsMap[card.Suit] = group;
                }
                group.Add(card);
            }

            int maxPoints = 0;
            Suit? bestSuit = null;
            bool isFlor = false;
            string details = string.Empty;

            foreach (var kvp in suitsMap)
            {
                if (kvp.Value.Count == 3)
                {
                    isFlor = true;
                    bestSuit = kvp.Key;
                    maxPoints = 20 + kvp.Value[0].GetEnvidoValue() + kvp.Value[1].GetEnvidoValue() + kvp.Value[2].GetEnvidoValue();
                    details = $"Flor de {Card.GetSuitName(kvp.Key)} ({maxPoints})";
                    break;
                }
            }

            if (!isFlor)
            {
                foreach (var kvp in suitsMap)
                {
                    var group = kvp.Value;
                    if (group.Count >= 2)
                    {
                        var values = new List<int>(group.Count);
                        for (int i = 0; i < group.Count; i++) values.Add(group[i].GetEnvidoValue());
                        values.Sort((a, b) => b.CompareTo(a));

                        int pts = 20 + values[0] + values[1];
                        if (pts > maxPoints)
                        {
                            maxPoints = pts;
                            bestSuit = kvp.Key;
                            details = $"{Card.GetSuitName(kvp.Key)}: 20 + {values[0]} + {values[1]} = {pts}";
                        }
                    }
                }

                if (maxPoints == 0)
                {
                    int bestVal = -1;
                    for (int i = 0; i < cards.Count; i++)
                    {
                        Card c = cards[i];
                        if (c == null) continue;
                        int val = c.GetEnvidoValue();
                        if (val > bestVal)
                        {
                            bestVal = val;
                            bestSuit = c.Suit;
                        }
                    }
                    maxPoints = bestVal < 0 ? 0 : bestVal;
                    details = $"Maior carta avulsa: {maxPoints}";
                }
            }

            if (modifiers != null)
            {
                if (modifiers.BonusEnvido != 0)
                {
                    maxPoints += modifiers.BonusEnvido;
                    details += $" (+{modifiers.BonusEnvido} Curinga)";
                }

                if (modifiers.BonusEnvidoOros != 0 && bestSuit == Suit.Oros)
                {
                    maxPoints += modifiers.BonusEnvidoOros;
                    details += $" (+{modifiers.BonusEnvidoOros} Ouro de San Telmo)";
                }
            }

            return new EnvidoResult(maxPoints, bestSuit, isFlor, details);
        }

        public static EnvidoContestResult ResolveContest(int playerPoints, int opponentPoints, bool isPlayerMano)
        {
            if (playerPoints > opponentPoints)
            {
                return new EnvidoContestResult(Side.Player, $"Jogador tem {playerPoints} contra {opponentPoints}");
            }
            if (opponentPoints > playerPoints)
            {
                return new EnvidoContestResult(Side.Opponent, $"Adversário tem {opponentPoints} contra {playerPoints}");
            }

            Side winner = isPlayerMano ? Side.Player : Side.Opponent;
            string winnerLabel = winner == Side.Player ? "Jogador" : "Adversário";
            return new EnvidoContestResult(winner, $"Empate em {playerPoints} pontos! Venceu o Mano ({winnerLabel})");
        }
    }
}
