using System;

namespace Truco.Core
{
    public enum Suit
    {
        Bastos = 0,
        Copas = 1,
        Oros = 2,
        Espadas = 3
    }

    [Serializable]
    public struct CardModifiers
    {
        public int ExtraPower;
    }

    public sealed class TrucoModifiers
    {
        public bool JokerGritoPorteno { get; set; }
        public bool JokerGauchoAstuto { get; set; }
        public int JokerBonusFiguras3rdTrick { get; set; }
        public int BonusEnvido { get; set; }
        public int BonusEnvidoOros { get; set; }
        public float ShopDiscount { get; set; }
    }

    public readonly struct TrickContext
    {
        public int TrickIndex { get; }
        public TrucoModifiers Modifiers { get; }

        public TrickContext(int trickIndex, TrucoModifiers modifiers = null)
        {
            TrickIndex = trickIndex;
            Modifiers = modifiers;
        }
    }

    public sealed class Card
    {
        public static readonly int[] ValidValues = { 1, 2, 3, 4, 5, 6, 7, 10, 11, 12 };

        public int Value { get; }
        public Suit Suit { get; }
        public string Id { get; }
        public CardModifiers Modifiers { get; }
        public int SpriteCol { get; }
        public int SpriteRow => (int)Suit;
        public string SpriteKey => $"{Suit.ToString().ToUpperInvariant()}_{Value}";

        public Card(int value, Suit suit, string id = null, CardModifiers modifiers = default)
        {
            if (!IsValidValue(value))
            {
                throw new ArgumentException($"Carta inválida no Truco Gaudério: valor {value}. O baralho não possui cartas 8 e 9.", nameof(value));
            }

            Value = value;
            Suit = suit;
            Id = string.IsNullOrEmpty(id) ? $"{value}_{suit}_{Guid.NewGuid().ToString("N").Substring(0, 6)}" : id;
            Modifiers = modifiers;
            SpriteCol = MapSpriteColumn(value);
        }

        public static bool IsValidValue(int value)
        {
            for (int i = 0; i < ValidValues.Length; i++)
            {
                if (ValidValues[i] == value) return true;
            }
            return false;
        }

        private static int MapSpriteColumn(int value)
        {
            return value switch
            {
                1 => 12,
                2 => 0,
                3 => 1,
                4 => 2,
                5 => 3,
                6 => 4,
                7 => 5,
                10 => 8,
                11 => 9,
                12 => 11,
                _ => 0
            };
        }

        public static string GetSuitName(Suit suit)
        {
            return suit switch
            {
                Suit.Bastos => "Bastos",
                Suit.Copas => "Copas",
                Suit.Oros => "Oros",
                Suit.Espadas => "Espadas",
                _ => suit.ToString()
            };
        }

        public int GetBaseTrucoPower()
        {
            if (Value == 1 && Suit == Suit.Espadas) return 14;
            if (Value == 1 && Suit == Suit.Bastos) return 13;
            if (Value == 7 && Suit == Suit.Espadas) return 12;
            if (Value == 7 && Suit == Suit.Oros) return 11;

            if (Value == 3) return 10;
            if (Value == 2) return 9;
            if (Value == 1) return 8;

            if (Value == 12) return 7;
            if (Value == 11) return 6;
            if (Value == 10) return 5;

            if (Value == 7) return 4;
            if (Value == 6) return 3;
            if (Value == 5) return 2;
            if (Value == 4) return 1;

            return 0;
        }

        public int GetEffectiveTrucoPower(TrickContext context = default)
        {
            int power = GetBaseTrucoPower() + Modifiers.ExtraPower;
            TrucoModifiers mods = context.Modifiers;

            if (mods != null)
            {
                if (context.TrickIndex == 2 && (Value == 10 || Value == 11 || Value == 12) && mods.JokerBonusFiguras3rdTrick > 0)
                {
                    power += mods.JokerBonusFiguras3rdTrick;
                }

                if (Value == 4 && mods.JokerGauchoAstuto)
                {
                    power = 5;
                }
            }

            return power;
        }

        public int GetEnvidoValue()
        {
            return Value >= 1 && Value <= 7 ? Value : 0;
        }

        public bool IsBravo() => GetBaseTrucoPower() >= 11;

        public string GetDisplayName()
        {
            if (Value == 1 && Suit == Suit.Espadas) return "Ancho de Espadas (Macho)";
            if (Value == 1 && Suit == Suit.Bastos) return "Ancho de Bastos (Hembra)";
            if (Value == 7 && Suit == Suit.Espadas) return "Siete Bravo";
            if (Value == 7 && Suit == Suit.Oros) return "Siete de Oro";
            string suitName = GetSuitName(Suit);
            if (Value == 1) return $"1 de {suitName} (Falso)";
            if (Value == 10) return $"Sota de {suitName}";
            if (Value == 11) return $"Caballo de {suitName}";
            if (Value == 12) return $"Rey de {suitName}";
            return $"{Value} de {suitName}";
        }

        public Card Clone() => new Card(Value, Suit, null, Modifiers);
    }
}
