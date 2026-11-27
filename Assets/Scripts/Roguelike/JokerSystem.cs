using System;
using System.Collections.Generic;
using Truco.Core;

namespace Truco.Roguelike
{
    public enum JokerRarity
    {
        Comum,
        Incomum,
        Raro
    }

    public sealed class MatchState
    {
        public int PlayerScore;
        public int OpponentScore;
        public int PointsToWin = 12;
        public bool IsPlayerMano = true;
        public int HandCount;
    }

    public sealed class JokerContext
    {
        public RunManager RunManager { get; set; }
        public TrucoEngine TrucoEngine { get; set; }
        public MatchState MatchState { get; set; }
        public Card PlayedCard { get; set; }
        public TrickSlot ResolvedTrick { get; set; }
    }

    public sealed class JokerDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string ImageKey { get; }
        public JokerRarity Rarity { get; }
        public int Price { get; }
        public string Description { get; }

        public Action<TrucoModifiers> ApplyModifiers { get; }
        public Func<JokerContext, string> OnMatchStart { get; }
        public Func<JokerContext, string> OnHandWon { get; }
        public Func<JokerContext, string> OnCardPlayed { get; }
        public Func<JokerContext, string> OnTrickResolved { get; }

        public JokerDefinition(
            string id,
            string name,
            string imageKey,
            JokerRarity rarity,
            int price,
            string description,
            Action<TrucoModifiers> applyModifiers = null,
            Func<JokerContext, string> onMatchStart = null,
            Func<JokerContext, string> onHandWon = null,
            Func<JokerContext, string> onCardPlayed = null,
            Func<JokerContext, string> onTrickResolved = null)
        {
            Id = id;
            Name = name;
            ImageKey = imageKey;
            Rarity = rarity;
            Price = price;
            Description = description;
            ApplyModifiers = applyModifiers;
            OnMatchStart = onMatchStart;
            OnHandWon = onHandWon;
            OnCardPlayed = onCardPlayed;
            OnTrickResolved = onTrickResolved;
        }
    }

    public static class JokerCatalog
    {
        public static readonly IReadOnlyList<JokerDefinition> All = new List<JokerDefinition>
        {
            new JokerDefinition(
                id: "joker_argentino",
                name: "Gaucho Truquero (Joker)",
                imageKey: "joker_argentino",
                rarity: JokerRarity.Raro,
                price: 10,
                description: "Vencer uma mão com Truco concede +$5 moedas e oponentes correm 30% mais rápido dos seus cantos.",
                applyModifiers: m => m.JokerGritoPorteno = true,
                onHandWon: ctx =>
                {
                    if (ctx.TrucoEngine != null && (int)ctx.TrucoEngine.CurrentBet >= 1)
                    {
                        ctx.RunManager?.AddCoins(5);
                        return "+$5 moedas do Gaucho Truquero!";
                    }
                    return null;
                }),
            new JokerDefinition(
                id: "joker_banana",
                name: "Gros Michel (A Banana)",
                imageKey: "joker_banana",
                rarity: JokerRarity.Comum,
                price: 6,
                description: "Garante +$4 moedas bônus por partida. 1 em 6 chance de se autodestruir a cada partida.",
                onMatchStart: ctx =>
                {
                    ctx.RunManager?.AddCoins(4);
                    if (ctx.RunManager != null && ctx.RunManager.NextRandomDouble() < (1.0 / 6.0))
                    {
                        ctx.RunManager.JokerManager.ScheduleRemoval("joker_banana");
                        return "¡Gros Michel estragou e se autodestruiu!";
                    }
                    return "+$4 moedas do Gros Michel!";
                }),
            new JokerDefinition(
                id: "joker_cherries",
                name: "Cerejas de Boteco",
                imageKey: "joker_cherries",
                rarity: JokerRarity.Incomum,
                price: 7,
                description: "Seu cálculo de Envido sempre recebe +5 pontos extras de bônus.",
                applyModifiers: m => m.BonusEnvido += 5),
            new JokerDefinition(
                id: "gaucho_astuto",
                name: "Gaucho Astuto (Jimbo)",
                imageKey: "joker_jimbo_1",
                rarity: JokerRarity.Incomum,
                price: 8,
                description: "Seus 4s passam a ter Força 5 no Truco (superam os 5s e empatam com as Sotas).",
                applyModifiers: m => m.JokerGauchoAstuto = true),
            new JokerDefinition(
                id: "ouro_de_san_telmo",
                name: "Ouro de San Telmo (Jimbo Dourado)",
                imageKey: "joker_jimbo_2",
                rarity: JokerRarity.Comum,
                price: 7,
                description: "Ganhe +$2 moedas cada vez que jogar uma carta de Oros na mesa.",
                onCardPlayed: ctx =>
                {
                    if (ctx.PlayedCard != null && ctx.PlayedCard.Suit == Suit.Oros)
                    {
                        ctx.RunManager?.AddCoins(2);
                        return "+$2 moedas por jogar Oros!";
                    }
                    return null;
                }),
            new JokerDefinition(
                id: "mate_amargo",
                name: "Mate Amargo",
                imageKey: "joker_0",
                rarity: JokerRarity.Comum,
                price: 6,
                description: "Vencer uma mão com Truco aceito concede +$5 moedas extras.",
                onHandWon: ctx =>
                {
                    if (ctx.TrucoEngine != null && (int)ctx.TrucoEngine.CurrentBet >= 1)
                    {
                        ctx.RunManager?.AddCoins(5);
                        return "+$5 moedas pelo Mate Amargo!";
                    }
                    return null;
                }),
            new JokerDefinition(
                id: "parda_da_sorte",
                name: "Parda da Sorte",
                imageKey: "joker_1",
                rarity: JokerRarity.Comum,
                price: 5,
                description: "Sempre que uma vaza empatar (Parda), ganhe +$3 moedas de consolo.",
                onTrickResolved: ctx =>
                {
                    if (ctx.ResolvedTrick != null && ctx.ResolvedTrick.Winner == TrickWinner.Tie)
                    {
                        ctx.RunManager?.AddCoins(3);
                        return "+$3 moedas pela Parda!";
                    }
                    return null;
                }),
            new JokerDefinition(
                id: "la_mano_de_dios",
                name: "La Mano de Dios",
                imageKey: "joker_2",
                rarity: JokerRarity.Raro,
                price: 11,
                description: "Na 3ª vaza, qualquer figura (10, 11, 12) sua ganha +5 de força de Truco!",
                applyModifiers: m => m.JokerBonusFiguras3rdTrick += 5),
            new JokerDefinition(
                id: "bife_de_chorizo",
                name: "Bife de Chorizo",
                imageKey: "joker_3",
                rarity: JokerRarity.Incomum,
                price: 9,
                description: "Você já inicia todas as partidas de boteco com +2 pontos de vantagem.",
                onMatchStart: ctx =>
                {
                    if (ctx.MatchState != null)
                    {
                        ctx.MatchState.PlayerScore += 2;
                        return "Iniciou com +2 tentos pelo Bife de Chorizo!";
                    }
                    return null;
                }),
            new JokerDefinition(
                id: "garcom_camarada",
                name: "Garçom Camarada",
                imageKey: "joker_4",
                rarity: JokerRarity.Incomum,
                price: 7,
                description: "Concede 25% de desconto em todas as compras e serviços da Loja.",
                applyModifiers: m => m.ShopDiscount = Math.Max(m.ShopDiscount, 0.25f))
        };

        public static JokerDefinition FindById(string id)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].Id == id) return All[i];
            }
            return null;
        }
    }

    public sealed class JokerManager
    {
        public int MaxSlots { get; }
        private readonly List<JokerDefinition> _equipped = new List<JokerDefinition>();
        private readonly List<string> _pendingRemovals = new List<string>();

        public IReadOnlyList<JokerDefinition> Equipped => _equipped;

        public JokerManager(int maxSlots = 5)
        {
            MaxSlots = maxSlots;
        }

        public bool Equip(JokerDefinition joker)
        {
            if (joker == null || _equipped.Count >= MaxSlots) return false;
            _equipped.Add(joker);
            return true;
        }

        public JokerDefinition Unequip(string jokerId)
        {
            for (int i = 0; i < _equipped.Count; i++)
            {
                if (_equipped[i].Id == jokerId)
                {
                    var item = _equipped[i];
                    _equipped.RemoveAt(i);
                    return item;
                }
            }
            return null;
        }

        public bool Has(string jokerId)
        {
            for (int i = 0; i < _equipped.Count; i++)
            {
                if (_equipped[i].Id == jokerId) return true;
            }
            return false;
        }

        public void ScheduleRemoval(string jokerId)
        {
            if (!string.IsNullOrEmpty(jokerId) && !_pendingRemovals.Contains(jokerId))
            {
                _pendingRemovals.Add(jokerId);
            }
        }

        public TrucoModifiers GetCombinedModifiers()
        {
            var modifiers = new TrucoModifiers();
            for (int i = 0; i < _equipped.Count; i++)
            {
                _equipped[i].ApplyModifiers?.Invoke(modifiers);
            }
            return modifiers;
        }

        public List<string> TriggerMatchStart(JokerContext ctx) => TriggerHook(j => j.OnMatchStart, ctx);
        public List<string> TriggerHandWon(JokerContext ctx) => TriggerHook(j => j.OnHandWon, ctx);
        public List<string> TriggerCardPlayed(JokerContext ctx) => TriggerHook(j => j.OnCardPlayed, ctx);
        public List<string> TriggerTrickResolved(JokerContext ctx) => TriggerHook(j => j.OnTrickResolved, ctx);

        private List<string> TriggerHook(Func<JokerDefinition, Func<JokerContext, string>> selector, JokerContext ctx)
        {
            var messages = new List<string>();
            for (int i = 0; i < _equipped.Count; i++)
            {
                var fn = selector(_equipped[i]);
                if (fn != null)
                {
                    string msg = fn(ctx);
                    if (!string.IsNullOrEmpty(msg)) messages.Add(msg);
                }
            }

            if (_pendingRemovals.Count > 0)
            {
                for (int i = 0; i < _pendingRemovals.Count; i++)
                {
                    Unequip(_pendingRemovals[i]);
                }
                _pendingRemovals.Clear();
            }

            return messages;
        }
    }
}
