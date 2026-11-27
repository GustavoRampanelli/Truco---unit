using System.Collections.Generic;

namespace Truco.Core
{
    public enum Side
    {
        Player,
        Opponent
    }

    public enum TrickWinner
    {
        None,
        Player,
        Opponent,
        Tie
    }

    public enum BetLevel
    {
        None = 0,
        Truco = 1,
        Retruco = 2,
        ValeCuatro = 3
    }

    public static class BetLevelInfo
    {
        public static string GetDisplayName(BetLevel level)
        {
            return level switch
            {
                BetLevel.None => "Normal",
                BetLevel.Truco => "¡TRUCO!",
                BetLevel.Retruco => "¡RETRUCO!",
                BetLevel.ValeCuatro => "¡VALE CUATRO!",
                _ => level.ToString()
            };
        }

        public static int GetAcceptedPoints(BetLevel level) => (int)level + 1;
        public static int GetDeclinedPoints(BetLevel level) => (int)level;

        public static BetLevel? GetNextBet(BetLevel level)
        {
            return level switch
            {
                BetLevel.None => BetLevel.Truco,
                BetLevel.Truco => BetLevel.Retruco,
                BetLevel.Retruco => BetLevel.ValeCuatro,
                _ => null
            };
        }
    }

    public sealed class TrickSlot
    {
        public Card PlayerCard { get; set; }
        public Card OpponentCard { get; set; }
        public TrickWinner Winner { get; set; } = TrickWinner.None;
    }

    public sealed class PendingBet
    {
        public BetLevel Level { get; }
        public Side From { get; }

        public PendingBet(BetLevel level, Side from)
        {
            Level = level;
            From = from;
        }
    }

    public sealed class TrucoEngine
    {
        public bool IsPlayerMano { get; }
        public TrucoModifiers Modifiers { get; }

        public int CurrentTrick { get; private set; }
        public TrickSlot[] Tricks { get; }

        public BetLevel CurrentBet { get; private set; } = BetLevel.None;
        public Side? LastBettor { get; private set; }
        public PendingBet BetPending { get; private set; }

        public bool HandFinished { get; private set; }
        public Side? HandWinner { get; private set; }
        public int PointsAwarded { get; private set; } = 1;
        public List<string> Log { get; } = new List<string>();

        public TrucoEngine(bool isPlayerMano = true, TrucoModifiers modifiers = null)
        {
            IsPlayerMano = isPlayerMano;
            Modifiers = modifiers ?? new TrucoModifiers();
            Tricks = new[] { new TrickSlot(), new TrickSlot(), new TrickSlot() };
        }

        public void PlayCard(Side side, Card card)
        {
            if (HandFinished || card == null) return;

            TrickSlot trick = Tricks[CurrentTrick];
            if (side == Side.Player)
                trick.PlayerCard = card;
            else
                trick.OpponentCard = card;

            if (trick.PlayerCard != null && trick.OpponentCard != null)
            {
                ResolveCurrentTrick();
            }
        }

        private void ResolveCurrentTrick()
        {
            TrickSlot trick = Tricks[CurrentTrick];
            var ctx = new TrickContext(CurrentTrick, Modifiers);

            int pPower = trick.PlayerCard.GetEffectiveTrucoPower(ctx);
            int oPower = trick.OpponentCard.GetEffectiveTrucoPower(ctx);

            if (pPower > oPower)
            {
                trick.Winner = TrickWinner.Player;
                Log.Add($"Vaza {CurrentTrick + 1}: Jogador venceu ({trick.PlayerCard.GetDisplayName()} vs {trick.OpponentCard.GetDisplayName()})");
            }
            else if (oPower > pPower)
            {
                trick.Winner = TrickWinner.Opponent;
                Log.Add($"Vaza {CurrentTrick + 1}: Adversário venceu ({trick.OpponentCard.GetDisplayName()} vs {trick.PlayerCard.GetDisplayName()})");
            }
            else
            {
                trick.Winner = TrickWinner.Tie;
                Log.Add($"Vaza {CurrentTrick + 1}: Empate / Parda! ({trick.PlayerCard.GetDisplayName()} empata com {trick.OpponentCard.GetDisplayName()})");
            }

            var result = CheckHandWinner();
            if (result.HasValue)
            {
                HandFinished = true;
                HandWinner = result.Value.winner;
                PointsAwarded = BetLevelInfo.GetAcceptedPoints(CurrentBet);
                Log.Add($"Fim da mão! Vencedor: {result.Value.winner} ({result.Value.reason})");
            }
            else
            {
                CurrentTrick++;
            }
        }

        public (Side winner, string reason)? CheckHandWinner()
        {
            TrickWinner t0 = Tricks[0].Winner;
            TrickWinner t1 = Tricks[1].Winner;
            TrickWinner t2 = Tricks[2].Winner;

            int playerWins = 0, oppWins = 0;
            for (int i = 0; i < 3; i++)
            {
                if (Tricks[i].Winner == TrickWinner.Player) playerWins++;
                else if (Tricks[i].Winner == TrickWinner.Opponent) oppWins++;
            }

            if (playerWins == 2) return (Side.Player, "Venceu 2 vazas");
            if (oppWins == 2) return (Side.Opponent, "Venceu 2 vazas");

            if (t0 == TrickWinner.Tie)
            {
                if (t1 == TrickWinner.Player) return (Side.Player, "Primeira empatou, venceu a segunda vaza");
                if (t1 == TrickWinner.Opponent) return (Side.Opponent, "Primeira empatou, venceu a segunda vaza");
                if (t1 == TrickWinner.Tie)
                {
                    if (t2 == TrickWinner.Player) return (Side.Player, "1ª e 2ª empatadas, venceu a 3ª vaza");
                    if (t2 == TrickWinner.Opponent) return (Side.Opponent, "1ª e 2ª empatadas, venceu a 3ª vaza");
                    if (t2 == TrickWinner.Tie)
                    {
                        Side manoWinner = IsPlayerMano ? Side.Player : Side.Opponent;
                        return (manoWinner, "Todas as vazas empatadas, venceu o Mano");
                    }
                }
                return null;
            }

            if (t0 != TrickWinner.None && t0 != TrickWinner.Tie && t1 == TrickWinner.Tie)
            {
                Side firstWinner = t0 == TrickWinner.Player ? Side.Player : Side.Opponent;
                return (firstWinner, "Venceu a 1ª vaza e a 2ª empatou");
            }

            if (t0 != TrickWinner.None && t1 != TrickWinner.None && t0 != t1 && t2 == TrickWinner.Tie)
            {
                Side firstWinner = t0 == TrickWinner.Player ? Side.Player : Side.Opponent;
                return (firstWinner, "Empate na 3ª vaza, desempatou pela 1ª vaza");
            }

            if (t2 == TrickWinner.Player) return (Side.Player, "Venceu a 3ª vaza");
            if (t2 == TrickWinner.Opponent) return (Side.Opponent, "Venceu a 3ª vaza");

            return null;
        }

        public Side GetLeadPlayerForCurrentTrick()
        {
            if (CurrentTrick == 0)
            {
                return IsPlayerMano ? Side.Player : Side.Opponent;
            }

            TrickWinner prevWinner = Tricks[CurrentTrick - 1].Winner;
            if (prevWinner == TrickWinner.Player) return Side.Player;
            if (prevWinner == TrickWinner.Opponent) return Side.Opponent;
            return IsPlayerMano ? Side.Player : Side.Opponent;
        }

        public bool ProposeBet(Side from, BetLevel betLevel)
        {
            if (betLevel == BetLevel.None) return false;
            if (BetPending != null || HandFinished) return false;
            if (LastBettor == from) return false;

            BetPending = new PendingBet(betLevel, from);
            Log.Add($"{(from == Side.Player ? "Jogador" : "Adversário")} gritou {BetLevelInfo.GetDisplayName(betLevel)}!");
            return true;
        }

        public BetLevel? AcceptBet(Side responder)
        {
            if (BetPending == null) return null;
            PendingBet bet = BetPending;
            CurrentBet = bet.Level;
            LastBettor = bet.From;
            BetPending = null;
            Log.Add($"{(responder == Side.Player ? "Jogador" : "Adversário")} aceitou: ¡QUIERO! (Vale {BetLevelInfo.GetAcceptedPoints(CurrentBet)} tentos)");
            return CurrentBet;
        }

        public (Side winner, int pointsWon)? DeclineBet(Side responder)
        {
            if (BetPending == null) return null;
            PendingBet bet = BetPending;
            Side winner = bet.From;
            int pointsWon = BetLevelInfo.GetDeclinedPoints(bet.Level);

            HandFinished = true;
            HandWinner = winner;
            PointsAwarded = pointsWon;
            BetPending = null;

            Log.Add($"{(responder == Side.Player ? "Jogador" : "Adversário")} correu: ¡NO QUIERO! ({winner} ganha {pointsWon} ponto(s))");
            return (winner, pointsWon);
        }

        public (Side winner, int pointsWon)? Fold(Side surrenderer)
        {
            if (HandFinished) return null;
            Side winner = surrenderer == Side.Player ? Side.Opponent : Side.Player;
            int pointsWon = BetLevelInfo.GetAcceptedPoints(CurrentBet);

            HandFinished = true;
            HandWinner = winner;
            PointsAwarded = pointsWon;
            Log.Add($"{(surrenderer == Side.Player ? "Jogador" : "Adversário")} se fue al mazo. ({winner} ganha {pointsWon} ponto(s))");
            return (winner, pointsWon);
        }
    }
}
