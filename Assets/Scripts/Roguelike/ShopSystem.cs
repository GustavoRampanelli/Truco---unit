using System;
using System.Collections.Generic;
using Truco.Core;

namespace Truco.Roguelike
{
    public sealed class ShopJokerOffer
    {
        public JokerDefinition Joker { get; }
        public int FinalPrice { get; }

        public ShopJokerOffer(JokerDefinition joker, int finalPrice)
        {
            Joker = joker;
            FinalPrice = finalPrice;
        }
    }

    public sealed class ShopCardOffer
    {
        public Card Card { get; }
        public string DisplayName { get; }
        public int FinalPrice { get; }

        public ShopCardOffer(Card card, string displayName, int finalPrice)
        {
            Card = card;
            DisplayName = displayName;
            FinalPrice = finalPrice;
        }
    }

    public sealed class ShopDrinkOffer
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public int FinalPrice { get; }

        public ShopDrinkOffer(string id, string name, string description, int finalPrice)
        {
            Id = id;
            Name = name;
            Description = description;
            FinalPrice = finalPrice;
        }
    }

    public readonly struct ShopActionResult
    {
        public bool Success { get; }
        public string Message { get; }

        public ShopActionResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }

    public sealed class ShopSystem
    {
        private readonly RunManager _run;
        private readonly Random _rng;

        public List<ShopJokerOffer> JokersForSale { get; } = new List<ShopJokerOffer>();
        public List<ShopCardOffer> CardsForSale { get; } = new List<ShopCardOffer>();
        public List<ShopDrinkOffer> DrinksForSale { get; } = new List<ShopDrinkOffer>();
        public int PurgeCost { get; private set; } = 8;

        public ShopSystem(RunManager run, Random rng = null)
        {
            _run = run;
            _rng = rng ?? new Random();
        }

        public void Restock()
        {
            float discount = _run.JokerManager.GetCombinedModifiers().ShopDiscount;
            int ApplyDiscount(int price) => Math.Max(1, (int)Math.Round(price * (1f - discount)));

            JokersForSale.Clear();
            var availableJokers = new List<JokerDefinition>();
            for (int i = 0; i < JokerCatalog.All.Count; i++)
            {
                var j = JokerCatalog.All[i];
                if (!_run.JokerManager.Has(j.Id)) availableJokers.Add(j);
            }
            Shuffle(availableJokers);
            int jokerCount = Math.Min(3, availableJokers.Count);
            for (int i = 0; i < jokerCount; i++)
            {
                var j = availableJokers[i];
                JokersForSale.Add(new ShopJokerOffer(j, ApplyDiscount(j.Price)));
            }

            CardsForSale.Clear();
            var pool = new List<(int val, Suit suit, string name, int price)>
            {
                (1, Suit.Espadas, "Ancho de Espadas Extra", 15),
                (1, Suit.Bastos, "Ancho de Bastos Extra", 13),
                (7, Suit.Espadas, "Siete Bravo Extra", 11),
                (7, Suit.Oros, "Siete de Oro Extra", 10),
                (3, Suit.Copas, "3 de Copas Forte", 7),
                (2, Suit.Oros, "2 de Oros de Sorte", 6)
            };
            Shuffle(pool);
            for (int i = 0; i < 2; i++)
            {
                var entry = pool[i];
                CardsForSale.Add(new ShopCardOffer(new Card(entry.val, entry.suit), entry.name, ApplyDiscount(entry.price)));
            }

            PurgeCost = ApplyDiscount(8);

            DrinksForSale.Clear();
            DrinksForSale.Add(new ShopDrinkOffer("fernet", "Fernet com Cola", "Na próxima partida, receba +$1 moeda por cada vaza ganha.", ApplyDiscount(6)));
            DrinksForSale.Add(new ShopDrinkOffer("quilmes", "Cerveja Gelada", "Recupera 1 vida da run imediatamente.", ApplyDiscount(12)));
        }

        public ShopActionResult BuyJoker(string jokerId)
        {
            int idx = JokersForSale.FindIndex(x => x.Joker.Id == jokerId);
            if (idx == -1) return new ShopActionResult(false, "Curinga não encontrado na loja.");

            var offer = JokersForSale[idx];
            if (_run.Coins < offer.FinalPrice) return new ShopActionResult(false, "Moedas insuficientes!");
            if (_run.JokerManager.Equipped.Count >= _run.JokerManager.MaxSlots)
                return new ShopActionResult(false, "Slots de Curinga cheios (máximo atingido)!");

            _run.SpendCoins(offer.FinalPrice);
            _run.JokerManager.Equip(offer.Joker);
            JokersForSale.RemoveAt(idx);
            return new ShopActionResult(true, $"Equipou {offer.Joker.Name}!");
        }

        public ShopActionResult SellJoker(string jokerId)
        {
            var removed = _run.JokerManager.Unequip(jokerId);
            if (removed == null) return new ShopActionResult(false, "Curinga não está equipado.");

            int sellPrice = Math.Max(1, (int)Math.Floor(removed.Price * 0.5f));
            _run.AddCoins(sellPrice);
            return new ShopActionResult(true, $"Vendeu {removed.Name} por ${sellPrice} moedas.");
        }

        public ShopActionResult BuyCard(int index)
        {
            if (index < 0 || index >= CardsForSale.Count) return new ShopActionResult(false, "Carta não encontrada.");
            var offer = CardsForSale[index];
            if (_run.Coins < offer.FinalPrice) return new ShopActionResult(false, "Moedas insuficientes!");

            _run.SpendCoins(offer.FinalPrice);
            _run.PlayerDeck.AddCard(offer.Card);
            CardsForSale.RemoveAt(index);
            return new ShopActionResult(true, $"Adicionou {offer.DisplayName} ao seu baralho!");
        }

        public ShopActionResult PurgeCard(string cardId)
        {
            if (_run.Coins < PurgeCost) return new ShopActionResult(false, "Moedas insuficientes para remover a carta.");
            if (_run.PlayerDeck.Size <= 20) return new ShopActionResult(false, "Seu baralho precisa ter pelo menos 20 cartas!");

            var removed = _run.PlayerDeck.RemoveCard(cardId);
            if (removed == null) return new ShopActionResult(false, "Carta não encontrada no baralho.");

            _run.SpendCoins(PurgeCost);
            return new ShopActionResult(true, $"Removeu {removed.GetDisplayName()} do baralho!");
        }

        public ShopActionResult BuyDrink(string drinkId)
        {
            int idx = DrinksForSale.FindIndex(d => d.Id == drinkId);
            if (idx == -1) return new ShopActionResult(false, "Item não encontrado.");
            var drink = DrinksForSale[idx];
            if (_run.Coins < drink.FinalPrice) return new ShopActionResult(false, "Moedas insuficientes!");

            _run.SpendCoins(drink.FinalPrice);
            if (drinkId == "quilmes")
            {
                _run.HealLife(1);
            }
            else if (drinkId == "fernet")
            {
                _run.FernetBuffActive = true;
            }
            DrinksForSale.RemoveAt(idx);
            return new ShopActionResult(true, $"Comprou e consumiu {drink.Name}!");
        }

        private void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
