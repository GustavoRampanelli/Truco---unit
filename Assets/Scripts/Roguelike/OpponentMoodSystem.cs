using System;
using System.Collections.Generic;
using Truco.Core;

namespace Truco.Roguelike
{
    public enum OpponentMood
    {
        Calmo = 0,
        Desconfiado = 1,
        Irritado = 2,
        Euforico = 3
    }

    public enum MatchMoodEvent
    {
        MatchStart,
        HandEnd,
        PlayerCalledTruco,
        PlayerWonEnvido,
        OpponentWonHand,
        PlayerBluffSucceeded
    }

    public readonly struct MoodProfile
    {
        public OpponentMood Mood { get; }
        public string Label { get; }
        public string Subtitle { get; }
        public string TransitionSpeech { get; }
        public OpponentPersonality Personality { get; }

        public MoodProfile(
            OpponentMood mood,
            string label,
            string subtitle,
            string transitionSpeech,
            OpponentPersonality personality)
        {
            Mood = mood;
            Label = label;
            Subtitle = subtitle;
            TransitionSpeech = transitionSpeech;
            Personality = personality;
        }
    }

    public readonly struct RoundChallenge
    {
        public int RoundIndex { get; }
        public string BarName { get; }
        public string RoundTitle { get; }
        public int PointsToWin { get; }
        public int RewardCoins { get; }
        public float IntensityBonus { get; }

        public RoundChallenge(int roundIndex, string barName, string roundTitle, int pointsToWin, int rewardCoins, float intensityBonus)
        {
            RoundIndex = roundIndex;
            BarName = barName;
            RoundTitle = roundTitle;
            PointsToWin = pointsToWin;
            RewardCoins = rewardCoins;
            IntensityBonus = intensityBonus;
        }
    }

    public static class RivalConfig
    {
        public const string RivalName = "Osvaldo \"El Gaucho\" Fierro";
        public const string RivalBaseRole = "Truqueiro do Boteco";

        public static readonly IReadOnlyList<RoundChallenge> Rounds = new List<RoundChallenge>
        {
            new RoundChallenge(0, "La Esquina de San Telmo", "Rodada 1: Esquenta no Balcão", 8, 14, 0.00f),
            new RoundChallenge(1, "El Bodegón del Abasto", "Rodada 2: Mesa Quente", 12, 22, 0.08f),
            new RoundChallenge(2, "La Cueva del Patrón", "Rodada 3: Duelo Final pelo Boteco", 15, 40, 0.15f)
        };

        public static MoodProfile GetMoodProfile(OpponentMood mood, float intensityBonus = 0f)
        {
            return mood switch
            {
                OpponentMood.Calmo => new MoodProfile(
                    OpponentMood.Calmo,
                    "CALMO",
                    "Analisando o jogo sem pressa",
                    "Tranquilo, che... Vamos ver que cartas tenés.",
                    new OpponentPersonality
                    {
                        Name = RivalName,
                        BluffChance = Math.Min(0.6f, 0.14f + intensityBonus * 0.5f),
                        Cautiousness = Math.Max(0.1f, 0.38f - intensityBonus * 0.3f),
                        Aggression = Math.Min(0.95f, 0.45f + intensityBonus)
                    }),
                OpponentMood.Desconfiado => new MoodProfile(
                    OpponentMood.Desconfiado,
                    "DESCONFIADO",
                    "Olho fechado — desconfia de blefe!",
                    "¿Me estás chamuyando, che? Te voy a medir...",
                    new OpponentPersonality
                    {
                        Name = RivalName,
                        BluffChance = Math.Min(0.65f, 0.24f + intensityBonus * 0.5f),
                        Cautiousness = Math.Max(0.12f, 0.28f - intensityBonus * 0.2f),
                        Aggression = Math.Min(0.95f, 0.65f + intensityBonus)
                    }),
                OpponentMood.Irritado => new MoodProfile(
                    OpponentMood.Irritado,
                    "IRRITADO",
                    "Sangue quente — aposta alto e não corre!",
                    "¡Basta de gritos! ¡Aquí mando yo en la mesa!",
                    new OpponentPersonality
                    {
                        Name = RivalName,
                        BluffChance = Math.Min(0.75f, 0.34f + intensityBonus * 0.6f),
                        Cautiousness = 0.12f,
                        Aggression = Math.Min(0.98f, 0.85f + intensityBonus)
                    }),
                OpponentMood.Euforico => new MoodProfile(
                    OpponentMood.Euforico,
                    "EUFÓRICO",
                    "Confiante e zombeteiro com a vantagem!",
                    "¡Ja! ¡Servite otro mate que esta mesa es mía!",
                    new OpponentPersonality
                    {
                        Name = RivalName,
                        BluffChance = Math.Min(0.7f, 0.22f + intensityBonus * 0.5f),
                        Cautiousness = 0.18f,
                        Aggression = Math.Min(0.95f, 0.72f + intensityBonus)
                    }),
                _ => GetMoodProfile(OpponentMood.Calmo, intensityBonus)
            };
        }

        public static OpponentMood EvaluateNextMood(
            OpponentMood currentMood,
            int playerScore,
            int opponentScore,
            int pointsToWin,
            MatchMoodEvent triggerEvent)
        {
            int diff = playerScore - opponentScore;
            bool nearEnd = playerScore >= pointsToWin - 3 || opponentScore >= pointsToWin - 3;

            if (triggerEvent == MatchMoodEvent.MatchStart)
            {
                return OpponentMood.Calmo;
            }

            if (triggerEvent == MatchMoodEvent.PlayerBluffSucceeded || diff >= 3)
            {
                return OpponentMood.Irritado;
            }

            if (diff <= -3 || triggerEvent == MatchMoodEvent.OpponentWonHand && opponentScore > playerScore + 1)
            {
                return OpponentMood.Euforico;
            }

            if (triggerEvent == MatchMoodEvent.PlayerCalledTruco || triggerEvent == MatchMoodEvent.PlayerWonEnvido || nearEnd)
            {
                return currentMood == OpponentMood.Irritado ? OpponentMood.Irritado : OpponentMood.Desconfiado;
            }

            if (Math.Abs(diff) <= 1)
            {
                return currentMood == OpponentMood.Euforico ? OpponentMood.Desconfiado : OpponentMood.Calmo;
            }

            return currentMood;
        }
    }
}
