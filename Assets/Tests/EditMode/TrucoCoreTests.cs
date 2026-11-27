using System;
using System.Linq;
using NUnit.Framework;
using Truco.Core;
using Truco.Roguelike;

namespace Truco.Tests.EditMode
{
    public class TrucoCoreTests
    {
        [Test]
        public void CleanDeck_Rejects8And9_Has40CardsAndCorrectHierarchy()
        {
            Assert.Throws<ArgumentException>(() => new Card(8, Suit.Espadas));
            Assert.Throws<ArgumentException>(() => new Card(9, Suit.Oros));

            Assert.AreEqual(14, new Card(1, Suit.Espadas).GetBaseTrucoPower());
            Assert.AreEqual(13, new Card(1, Suit.Bastos).GetBaseTrucoPower());
            Assert.AreEqual(12, new Card(7, Suit.Espadas).GetBaseTrucoPower());
            Assert.AreEqual(11, new Card(7, Suit.Oros).GetBaseTrucoPower());
            Assert.AreEqual(10, new Card(3, Suit.Copas).GetBaseTrucoPower());
            Assert.AreEqual(9, new Card(2, Suit.Oros).GetBaseTrucoPower());
            Assert.AreEqual(8, new Card(1, Suit.Copas).GetBaseTrucoPower());
            Assert.AreEqual(7, new Card(12, Suit.Espadas).GetBaseTrucoPower());
            Assert.AreEqual(6, new Card(11, Suit.Bastos).GetBaseTrucoPower());
            Assert.AreEqual(5, new Card(10, Suit.Oros).GetBaseTrucoPower());
            Assert.AreEqual(4, new Card(7, Suit.Copas).GetBaseTrucoPower());
            Assert.AreEqual(3, new Card(6, Suit.Bastos).GetBaseTrucoPower());
            Assert.AreEqual(2, new Card(5, Suit.Espadas).GetBaseTrucoPower());
            Assert.AreEqual(1, new Card(4, Suit.Copas).GetBaseTrucoPower());

            var deck = new Deck();
            Assert.AreEqual(40, deck.Size);
            var stats = deck.GetStats();
            Assert.AreEqual(10, stats.Bastos);
            Assert.AreEqual(10, stats.Copas);
            Assert.AreEqual(10, stats.Oros);
            Assert.AreEqual(10, stats.Espadas);
            Assert.AreEqual(4, stats.Bravos);

            Assert.IsFalse(deck.Cards.Any(c => c.SpriteCol == 6 || c.SpriteCol == 7));
            Assert.AreEqual(12, new Card(1, Suit.Espadas).SpriteCol);
            Assert.AreEqual(5, new Card(7, Suit.Espadas).SpriteCol);
            Assert.AreEqual(8, new Card(10, Suit.Oros).SpriteCol);
            Assert.AreEqual(9, new Card(11, Suit.Bastos).SpriteCol);
            Assert.AreEqual(11, new Card(12, Suit.Espadas).SpriteCol);
        }

        [Test]
        public void EnvidoAndFlor_CalculateCorrectlyAndBreakTiesByMano()
        {
            var hand33 = new[] { new Card(7, Suit.Oros), new Card(6, Suit.Oros), new Card(4, Suit.Espadas) };
            var res33 = EnvidoEngine.CalculateHandEnvido(hand33);
            Assert.IsFalse(res33.IsFlor);
            Assert.AreEqual(33, res33.Points);

            var handFigures = new[] { new Card(12, Suit.Copas), new Card(11, Suit.Copas), new Card(2, Suit.Copas) };
            var resFigures = EnvidoEngine.CalculateHandEnvido(handFigures);
            Assert.IsTrue(resFigures.IsFlor);
            Assert.AreEqual(22, resFigures.Points);

            var handFlor = new[] { new Card(1, Suit.Espadas), new Card(7, Suit.Espadas), new Card(3, Suit.Espadas) };
            var resFlor = EnvidoEngine.CalculateHandEnvido(handFlor);
            Assert.IsTrue(resFlor.IsFlor);
            Assert.AreEqual(31, resFlor.Points);

            var contest = EnvidoEngine.ResolveContest(30, 30, isPlayerMano: true);
            Assert.AreEqual(Side.Player, contest.Winner);
        }

        [Test]
        public void TrucoEngine_HandlesAllPardaRulesAndBets()
        {
            var macho = new Card(1, Suit.Espadas);
            var hembra = new Card(1, Suit.Bastos);
            var tres = new Card(3, Suit.Copas);
            var dos = new Card(2, Suit.Oros);
            var rey = new Card(12, Suit.Espadas);
            var seis = new Card(6, Suit.Bastos);
            var cinco = new Card(5, Suit.Espadas);
            var quatro = new Card(4, Suit.Copas);

            // Parda 1: tie 1st, 2nd decides
            var eng1 = new TrucoEngine(true);
            eng1.PlayCard(Side.Player, tres);
            eng1.PlayCard(Side.Opponent, new Card(3, Suit.Espadas));
            Assert.AreEqual(TrickWinner.Tie, eng1.Tricks[0].Winner);
            eng1.PlayCard(Side.Player, hembra);
            eng1.PlayCard(Side.Opponent, rey);
            Assert.IsTrue(eng1.HandFinished);
            Assert.AreEqual(Side.Player, eng1.HandWinner);

            // Parda 2: win 1st, tie 2nd -> immediate win
            var eng2 = new TrucoEngine(true);
            eng2.PlayCard(Side.Player, macho);
            eng2.PlayCard(Side.Opponent, quatro);
            eng2.PlayCard(Side.Player, dos);
            eng2.PlayCard(Side.Opponent, new Card(2, Suit.Bastos));
            Assert.IsTrue(eng2.HandFinished);
            Assert.AreEqual(Side.Player, eng2.HandWinner);

            // Parda 3: 1x1, tie 3rd -> 1st trick winner wins
            var eng3 = new TrucoEngine(false);
            eng3.PlayCard(Side.Player, macho);
            eng3.PlayCard(Side.Opponent, quatro);
            eng3.PlayCard(Side.Player, cinco);
            eng3.PlayCard(Side.Opponent, tres);
            eng3.PlayCard(Side.Player, dos);
            eng3.PlayCard(Side.Opponent, new Card(2, Suit.Espadas));
            Assert.IsTrue(eng3.HandFinished);
            Assert.AreEqual(Side.Player, eng3.HandWinner);

            // Parda 4: triple tie -> Mano wins
            var eng4 = new TrucoEngine(true);
            eng4.PlayCard(Side.Player, tres);
            eng4.PlayCard(Side.Opponent, new Card(3, Suit.Oros));
            eng4.PlayCard(Side.Player, dos);
            eng4.PlayCard(Side.Opponent, new Card(2, Suit.Bastos));
            eng4.PlayCard(Side.Player, seis);
            eng4.PlayCard(Side.Opponent, new Card(6, Suit.Copas));
            Assert.IsTrue(eng4.HandFinished);
            Assert.AreEqual(Side.Player, eng4.HandWinner);

            // Betting flow
            var betEng = new TrucoEngine(true);
            Assert.IsTrue(betEng.ProposeBet(Side.Player, BetLevel.Truco));
            Assert.AreEqual(BetLevel.Truco, betEng.AcceptBet(Side.Opponent));
            Assert.IsTrue(betEng.ProposeBet(Side.Opponent, BetLevel.Retruco));
            var declined = betEng.DeclineBet(Side.Player);
            Assert.IsTrue(declined.HasValue);
            Assert.AreEqual(Side.Opponent, declined.Value.winner);
            Assert.AreEqual(2, declined.Value.pointsWon);
        }

        [Test]
        public void Roguelike_JokersShopAndOpponentMoodsWorkCorrectly()
        {
            var run = new RunManager(new Random(42));
            Assert.AreEqual(15, run.Coins);
            Assert.AreEqual(3, run.Lives);
            Assert.AreEqual(40, run.PlayerDeck.Size);

            var gaucho = JokerCatalog.FindById("gaucho_astuto");
            Assert.IsTrue(run.JokerManager.Equip(gaucho));
            var mods = run.JokerManager.GetCombinedModifiers();
            Assert.IsTrue(mods.JokerGauchoAstuto);
            Assert.AreEqual(5, new Card(4, Suit.Espadas).GetEffectiveTrucoPower(new TrickContext(0, mods)));

            var manoDios = JokerCatalog.FindById("la_mano_de_dios");
            run.JokerManager.Equip(manoDios);
            mods = run.JokerManager.GetCombinedModifiers();
            Assert.AreEqual(10, new Card(10, Suit.Oros).GetEffectiveTrucoPower(new TrickContext(2, mods)));

            // Mood transitions (at least 3 distinct mood states, 4 implemented)
            Assert.AreEqual(OpponentMood.Calmo, RivalConfig.EvaluateNextMood(OpponentMood.Calmo, 0, 0, 12, MatchMoodEvent.MatchStart));
            Assert.AreEqual(OpponentMood.Desconfiado, RivalConfig.EvaluateNextMood(OpponentMood.Calmo, 4, 4, 12, MatchMoodEvent.PlayerCalledTruco));
            Assert.AreEqual(OpponentMood.Irritado, RivalConfig.EvaluateNextMood(OpponentMood.Desconfiado, 6, 2, 12, MatchMoodEvent.HandEnd));
            Assert.AreEqual(OpponentMood.Euforico, RivalConfig.EvaluateNextMood(OpponentMood.Calmo, 2, 6, 12, MatchMoodEvent.OpponentWonHand));

            // Shop discount & purge limit
            run.Shop.Restock();
            Assert.AreEqual(3, run.Shop.JokersForSale.Count);
            Assert.AreEqual(2, run.Shop.CardsForSale.Count);
            Assert.AreEqual(2, run.Shop.DrinksForSale.Count);
        }
    }
}
