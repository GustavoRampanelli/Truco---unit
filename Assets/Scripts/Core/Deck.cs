using System;
using System.Collections.Generic;

namespace Truco.Core
{
    public readonly struct DeckStats
    {
        public int Total { get; }
        public int Bastos { get; }
        public int Copas { get; }
        public int Oros { get; }
        public int Espadas { get; }
        public int Bravos { get; }

        public DeckStats(int total, int bastos, int copas, int oros, int espadas, int bravos)
        {
            Total = total;
            Bastos = bastos;
            Copas = copas;
            Oros = oros;
            Espadas = espadas;
            Bravos = bravos;
        }
    }

    public sealed class Deck
    {
        private readonly List<Card> _cards;

        public IReadOnlyList<Card> Cards => _cards;

        public Deck(IEnumerable<Card> initialCards = null)
        {
            _cards = initialCards != null ? new List<Card>(initialCards) : CreateStandard40Deck();
        }

        public static List<Card> CreateStandard40Deck()
        {
            var list = new List<Card>(40);
            Suit[] suits = { Suit.Bastos, Suit.Copas, Suit.Oros, Suit.Espadas };
            for (int s = 0; s < suits.Length; s++)
            {
                for (int v = 0; v < Card.ValidValues.Length; v++)
                {
                    list.Add(new Card(Card.ValidValues[v], suits[s]));
                }
            }
            return list;
        }

        public List<Card> GetShuffledCopy(Random rng = null)
        {
            rng ??= new Random();
            var copy = new List<Card>(_cards.Count);
            for (int i = 0; i < _cards.Count; i++)
            {
                copy.Add(_cards[i].Clone());
            }

            for (int i = copy.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (copy[i], copy[j]) = (copy[j], copy[i]);
            }
            return copy;
        }

        public void AddCard(Card card)
        {
            if (card == null) throw new ArgumentNullException(nameof(card));
            _cards.Add(card);
        }

        public Card RemoveCard(string cardId)
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i].Id == cardId)
                {
                    Card removed = _cards[i];
                    _cards.RemoveAt(i);
                    return removed;
                }
            }
            return null;
        }

        public int Size => _cards.Count;

        public DeckStats GetStats()
        {
            int bastos = 0, copas = 0, oros = 0, espadas = 0, bravos = 0;
            for (int i = 0; i < _cards.Count; i++)
            {
                Card c = _cards[i];
                switch (c.Suit)
                {
                    case Suit.Bastos: bastos++; break;
                    case Suit.Copas: copas++; break;
                    case Suit.Oros: oros++; break;
                    case Suit.Espadas: espadas++; break;
                }
                if (c.IsBravo()) bravos++;
            }
            return new DeckStats(_cards.Count, bastos, copas, oros, espadas, bravos);
        }
    }
}
