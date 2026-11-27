using System;
using System.Collections.Generic;
using Truco.Core;
using Truco.Roguelike;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Truco.Presentation
{
    public sealed class ShopController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CardSpriteDatabase _spriteDb;

        [Header("Coins & Lives")]
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _livesText;

        [Header("Jokers For Sale")]
        [SerializeField] private RectTransform _jokerSaleContainer;
        [SerializeField] private GameObject _jokerSaleItemPrefab;

        [Header("Equipped Jokers")]
        [SerializeField] private TMP_Text _equippedHeaderLabel;
        [SerializeField] private RectTransform _equippedJokersContainer;
        [SerializeField] private GameObject _equippedJokerPrefab;

        [Header("Cards For Sale")]
        [SerializeField] private RectTransform _cardSaleContainer;
        [SerializeField] private GameObject _cardSaleItemPrefab;

        [Header("Drinks")]
        [SerializeField] private RectTransform _drinkContainer;
        [SerializeField] private GameObject _drinkItemPrefab;

        [Header("Deck Stats")]
        [SerializeField] private TMP_Text _deckStatsText;

        [Header("Purge")]
        [SerializeField] private Button _btnPurge;
        [SerializeField] private TMP_Text _purgeCostText;
        [SerializeField] private GameObject _purgeModal;
        [SerializeField] private RectTransform _purgeCardList;
        [SerializeField] private GameObject _purgeCardItemPrefab;
        [SerializeField] private Button _btnCancelPurge;

        [Header("Next Round Info")]
        [SerializeField] private TMP_Text _nextRoundText;
        [SerializeField] private TMP_Text _opponentPreview;

        [Header("Continue")]
        [SerializeField] private Button _btnContinue;

        private RunManager _run;
        public event Action OnContinue;

        public void Initialize(RunManager run)
        {
            _run = run;
            _btnContinue?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.PlayClick();
                OnContinue?.Invoke();
            });
            _btnPurge?.onClick.AddListener(OpenPurgeModal);
            _btnCancelPurge?.onClick.AddListener(ClosePurgeModal);
        }

        public void RefreshShop()
        {
            UpdateHeader();
            RebuildJokerSaleItems();
            RebuildEquippedJokers();
            RebuildCardSaleItems();
            RebuildDrinkItems();
            UpdateDeckStats();
            UpdateNextRound();

            if (_purgeModal != null) _purgeModal.SetActive(false);
            if (_purgeCostText != null) _purgeCostText.text = $"Remover carta: ${_run.Shop.PurgeCost}";
        }

        private void UpdateHeader()
        {
            if (_coinsText != null) _coinsText.text = $"Moedas: ${_run.Coins}";
            if (_livesText != null) _livesText.text = $"Vidas: {_run.Lives}";
        }

        private void RebuildJokerSaleItems()
        {
            ClearChildren(_jokerSaleContainer);
            if (_jokerSaleItemPrefab == null || _jokerSaleContainer == null) return;

            foreach (var offer in _run.Shop.JokersForSale)
            {
                var go = Instantiate(_jokerSaleItemPrefab, _jokerSaleContainer);
                var texts = go.GetComponentsInChildren<TMP_Text>();
                if (texts.Length >= 3)
                {
                    texts[0].text = offer.Joker.Name;
                    texts[1].text = offer.Joker.Description;
                    texts[2].text = $"${offer.FinalPrice}";
                }

                var img = (go.transform.Find("IconFrame/Icon") ?? go.transform.Find("Icon"))?.GetComponent<Image>();
                if (img != null && _spriteDb != null)
                {
                    var spr = _spriteDb.GetJokerSprite(offer.Joker.ImageKey);
                    if (spr != null) img.sprite = spr;
                }

                string jokerId = offer.Joker.Id;
                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    bool canBuy = _run.Coins >= offer.FinalPrice && _run.JokerManager.Equipped.Count < _run.JokerManager.MaxSlots;
                    btn.interactable = canBuy;
                    btn.onClick.AddListener(() =>
                    {
                        var result = _run.Shop.BuyJoker(jokerId);
                        if (result.Success) SoundManager.Instance?.PlayCoin();
                        ToastSystem.Instance?.Show(result.Message);
                        RefreshShop();
                    });
                }
            }
        }

        private void RebuildEquippedJokers()
        {
            ClearChildren(_equippedJokersContainer);
            if (_equippedHeaderLabel != null)
                _equippedHeaderLabel.text = $"CURINGAS EQUIPADOS ({_run.JokerManager.Equipped.Count}/{_run.JokerManager.MaxSlots})";
            if (_equippedJokerPrefab == null || _equippedJokersContainer == null) return;

            foreach (var joker in _run.JokerManager.Equipped)
            {
                var go = Instantiate(_equippedJokerPrefab, _equippedJokersContainer);
                var texts = go.GetComponentsInChildren<TMP_Text>();
                if (texts.Length >= 2)
                {
                    texts[0].text = joker.Name;
                    texts[1].text = joker.Description;
                }

                var img = (go.transform.Find("IconFrame/Icon") ?? go.transform.Find("Icon"))?.GetComponent<Image>();
                if (img != null && _spriteDb != null)
                {
                    var spr = _spriteDb.GetJokerSprite(joker.ImageKey);
                    if (spr != null) img.sprite = spr;
                }

                string jokerId = joker.Id;
                int sellPrice = Math.Max(1, (int)Math.Floor(joker.Price * 0.5f));
                var sellBtn = go.transform.Find("SellButton")?.GetComponent<Button>();
                if (sellBtn != null)
                {
                    var sellTxt = sellBtn.GetComponentInChildren<TMP_Text>();
                    if (sellTxt != null) sellTxt.text = $"Vender +${sellPrice}";
                    sellBtn.onClick.AddListener(() =>
                    {
                        var result = _run.Shop.SellJoker(jokerId);
                        if (result.Success) SoundManager.Instance?.PlayCoin();
                        ToastSystem.Instance?.Show(result.Message);
                        RefreshShop();
                    });
                }
            }
        }

        private void RebuildCardSaleItems()
        {
            ClearChildren(_cardSaleContainer);
            if (_cardSaleItemPrefab == null || _cardSaleContainer == null) return;

            for (int i = 0; i < _run.Shop.CardsForSale.Count; i++)
            {
                var offer = _run.Shop.CardsForSale[i];
                var go = Instantiate(_cardSaleItemPrefab, _cardSaleContainer);
                var texts = go.GetComponentsInChildren<TMP_Text>();
                if (texts.Length >= 2)
                {
                    texts[0].text = offer.DisplayName;
                    texts[1].text = $"${offer.FinalPrice}";
                }

                var img = (go.transform.Find("IconFrame/Icon") ?? go.transform.Find("Icon"))?.GetComponent<Image>();
                if (img != null && _spriteDb != null)
                {
                    img.sprite = _spriteDb.GetCardSprite(offer.Card.Suit, offer.Card.Value);
                    img.preserveAspect = true;
                }

                int idx = i;
                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    btn.interactable = _run.Coins >= offer.FinalPrice;
                    btn.onClick.AddListener(() =>
                    {
                        var result = _run.Shop.BuyCard(idx);
                        if (result.Success) SoundManager.Instance?.PlayCoin();
                        ToastSystem.Instance?.Show(result.Message);
                        RefreshShop();
                    });
                }
            }
        }

        private void RebuildDrinkItems()
        {
            ClearChildren(_drinkContainer);
            if (_drinkItemPrefab == null || _drinkContainer == null) return;

            foreach (var drink in _run.Shop.DrinksForSale)
            {
                var go = Instantiate(_drinkItemPrefab, _drinkContainer);
                var texts = go.GetComponentsInChildren<TMP_Text>();
                if (texts.Length >= 3)
                {
                    texts[0].text = drink.Name;
                    texts[1].text = drink.Description;
                    texts[2].text = $"${drink.FinalPrice}";
                }

                var iconObj = go.transform.Find("IconFrame") ?? go.transform.Find("Icon");
                if (iconObj != null) iconObj.gameObject.SetActive(false);

                string drinkId = drink.Id;
                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    btn.interactable = _run.Coins >= drink.FinalPrice;
                    btn.onClick.AddListener(() =>
                    {
                        var result = _run.Shop.BuyDrink(drinkId);
                        if (result.Success) SoundManager.Instance?.PlayCoin();
                        ToastSystem.Instance?.Show(result.Message);
                        RefreshShop();
                    });
                }
            }
        }

        private void UpdateDeckStats()
        {
            if (_deckStatsText == null) return;
            var stats = _run.PlayerDeck.GetStats();
            _deckStatsText.text = $"Baralho: {stats.Total} cartas\n" +
                                  $"Bastos: {stats.Bastos} | Copas: {stats.Copas}\n" +
                                  $"Oros: {stats.Oros} | Espadas: {stats.Espadas}\n" +
                                  $"Bravos: {stats.Bravos}";
        }

        private void UpdateNextRound()
        {
            int nextIdx = _run.CurrentRoundIndex + 1;
            if (nextIdx < RivalConfig.Rounds.Count)
            {
                var next = RivalConfig.Rounds[nextIdx];
                if (_nextRoundText != null) _nextRoundText.text = $"Próxima: {next.BarName} ({next.PointsToWin} pts)";
            }
            else
            {
                if (_nextRoundText != null) _nextRoundText.text = "Rodada Final!";
            }

            if (_opponentPreview != null) _opponentPreview.text = RivalConfig.RivalName;
        }

        private void OpenPurgeModal()
        {
            if (_purgeModal == null) return;
            _purgeModal.SetActive(true);
            ClearChildren(_purgeCardList);

            if (_purgeCardItemPrefab == null || _purgeCardList == null) return;

            foreach (var card in _run.PlayerDeck.Cards)
            {
                var go = Instantiate(_purgeCardItemPrefab, _purgeCardList);
                var txt = go.GetComponentInChildren<TMP_Text>();
                if (txt != null) txt.text = card.GetDisplayName();

                var img = (go.transform.Find("IconFrame/Icon") ?? go.transform.Find("Icon"))?.GetComponent<Image>();
                if (img != null && _spriteDb != null)
                {
                    img.sprite = _spriteDb.GetCardSprite(card.Suit, card.Value);
                    img.preserveAspect = true;
                }

                string cardId = card.Id;
                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() =>
                    {
                        var result = _run.Shop.PurgeCard(cardId);
                        ToastSystem.Instance?.Show(result.Message);
                        if (result.Success) ClosePurgeModal();
                        RefreshShop();
                    });
                }
            }
        }

        private void ClosePurgeModal()
        {
            if (_purgeModal != null) _purgeModal.SetActive(false);
        }

        private static void ClearChildren(RectTransform container)
        {
            if (container == null) return;
            for (int i = container.childCount - 1; i >= 0; i--)
            {
                Destroy(container.GetChild(i).gameObject);
            }
        }
    }
}
