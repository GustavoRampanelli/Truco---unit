using System;
using System.Collections;
using System.Collections.Generic;
using Truco.Core;
using Truco.Roguelike;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Truco.Presentation
{
    public sealed class TableController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CardSpriteDatabase _spriteDb;
        [SerializeField] private GameObject _cardPrefab;
        [SerializeField] private Sprite _emptySlotSprite;
        [SerializeField] private Sprite _cardFaceBgSprite;
        [SerializeField] private Material _holoMat;
        [SerializeField] private Sprite _vazaActiveSprite;
        [SerializeField] private Sprite _vazaInactiveSprite;

        [Header("Player Hand")]
        [SerializeField] private RectTransform _playerHandContainer;
        [SerializeField] private RectTransform _activeJokersContainer;

        [Header("Trick Slots")]
        [SerializeField] private Image[] _vazaBoxes;
        [SerializeField] private GameObject[] _vazaActiveLabels;
        [SerializeField] private TMP_Text[] _vazaResultTexts;
        [SerializeField] private Image _trickSlotPlayer0;
        [SerializeField] private Image _trickSlotPlayer1;
        [SerializeField] private Image _trickSlotPlayer2;
        [SerializeField] private Image _trickSlotOpponent0;
        [SerializeField] private Image _trickSlotOpponent1;
        [SerializeField] private Image _trickSlotOpponent2;

        [Header("Scoreboard")]
        [SerializeField] private TMP_Text _playerScoreText;
        [SerializeField] private TMP_Text _opponentScoreText;
        [SerializeField] private TMP_Text _pointsToWinText;
        [SerializeField] private TMP_Text _manoIndicatorText;
        [SerializeField] private TMP_Text _roundLabel;
        [SerializeField] private GameObject[] _playerMatches;
        [SerializeField] private GameObject[] _oppMatches;

        [Header("Modifiers Box (Bottom Left)")]
        [SerializeField] private TMP_Text _modBarNameText;
        [SerializeField] private TMP_Text _modCoinsText;
        [SerializeField] private Image[] _modLivesIcons;
        [SerializeField] private TMP_Text _deckCountText;
        [SerializeField] private TMP_Text _trucoMultBadgeText;

        [Header("Opponent")]
        [SerializeField] private Image _opponentPortrait;
        [SerializeField] private Image _opponentFrame;
        [SerializeField] private Image _opponentMoodIcon;
        [SerializeField] private Sprite[] _moodSprites;
        [SerializeField] private TMP_Text _opponentNameText;
        [SerializeField] private TMP_Text _opponentMoodLabel;
        [SerializeField] private TMP_Text _speechBubbleText;
        [SerializeField] private GameObject _speechBubblePanel;
        [SerializeField] private GameObject[] _opponentHandCardBacks;

        [Header("Action Buttons")]
        [SerializeField] private Button _btnEnvido;
        [SerializeField] private Button _btnFlor;
        [SerializeField] private Button _btnTruco;
        [SerializeField] private Button _btnFold;

        [Header("Modals")]
        [SerializeField] private GameObject _betResponseModal;
        [SerializeField] private TMP_Text _betResponseTitle;
        [SerializeField] private Button _btnQuiero;
        [SerializeField] private Button _btnNoQuiero;
        [SerializeField] private Button _btnRetruco;
        [SerializeField] private Button _btnValeCuatro;

        [SerializeField] private GameObject _envidoResponseModal;
        [SerializeField] private TMP_Text _envidoResponseTitle;
        [SerializeField] private Button _btnEnvidoQuiero;
        [SerializeField] private Button _btnEnvidoNoQuiero;
        [SerializeField] private Button _btnRespondRealEnvido;
        [SerializeField] private Button _btnRespondFlor;

        [Header("Turn Indicator")]
        [SerializeField] private TMP_Text _turnIndicator;
        [SerializeField] private TMP_Text _handStakeText;
        [SerializeField] private TMP_Text _envidoPreviewText;

        [Header("Juice & Callouts")]
        [SerializeField] private RectTransform _shakeRoot;
        [SerializeField] private GameObject _bigCalloutPanel;
        [SerializeField] private TMP_Text _bigCalloutText;

        [Header("Match End")]
        [SerializeField] private GameObject _matchEndPanel;
        [SerializeField] private TMP_Text _matchEndTitle;
        [SerializeField] private TMP_Text _matchEndDetails;
        [SerializeField] private Button _btnMatchEndContinue;

        // Runtime state
        private RunManager _run;
        private MatchState _matchState;
        private TrucoEngine _trucoEngine;
        private OpponentAI _ai;
        private OpponentMood _currentMood;
        private List<Card> _playerHand = new List<Card>();
        private List<Card> _opponentHand = new List<Card>();
        private List<CardView> _playerCardViews = new List<CardView>();
        private bool _playerTurn;
        private bool _waitingForBetResponse;
        private bool _waitingForEnvidoResponse;
        private bool _envidoCalled;
        private EnvidoCallType _pendingEnvidoCallType;
        private Image[] _trickSlotsPlayer;
        private Image[] _trickSlotsOpponent;
        private Coroutine _aiCoroutine;

        public event Action<bool> OnMatchFinished; // true = player won

        public void Initialize(RunManager run)
        {
            _run = run;
            _trickSlotsPlayer = new[] { _trickSlotPlayer0, _trickSlotPlayer1, _trickSlotPlayer2 };
            _trickSlotsOpponent = new[] { _trickSlotOpponent0, _trickSlotOpponent1, _trickSlotOpponent2 };

            SetupButtons();
        }

        private void SetupButtons()
        {
            _btnEnvido?.onClick.AddListener(OnPlayerEnvido);
            _btnFlor?.onClick.AddListener(OnPlayerFlor);
            _btnTruco?.onClick.AddListener(OnPlayerTruco);
            _btnFold?.onClick.AddListener(OnPlayerFold);
            _btnQuiero?.onClick.AddListener(() => RespondToBet(true, false));
            _btnNoQuiero?.onClick.AddListener(() => RespondToBet(false, false));
            _btnRetruco?.onClick.AddListener(() => RespondToBet(true, true));
            _btnValeCuatro?.onClick.AddListener(() => { RespondToBet(true, false); OnPlayerValeCuatro(); });
            _btnEnvidoQuiero?.onClick.AddListener(() => RespondToEnvido(EnvidoResponseType.Quiero));
            _btnEnvidoNoQuiero?.onClick.AddListener(() => RespondToEnvido(EnvidoResponseType.NoQuiero));
            _btnRespondRealEnvido?.onClick.AddListener(() => RespondToEnvido(EnvidoResponseType.RealEnvido));
            _btnRespondFlor?.onClick.AddListener(() => RespondToEnvido(EnvidoResponseType.Flor));
            _btnMatchEndContinue?.onClick.AddListener(OnMatchEndContinue);
        }

        public void StartMatch()
        {
            var round = _run.GetCurrentRound();
            _matchState = new MatchState
            {
                PointsToWin = round.PointsToWin,
                IsPlayerMano = true
            };

            var profile = RivalConfig.GetMoodProfile(OpponentMood.Calmo, round.IntensityBonus);
            _currentMood = OpponentMood.Calmo;
            _ai = new OpponentAI(profile.Personality, _run.Rng);

            // Trigger joker match start hooks
            var ctx = new JokerContext { RunManager = _run, MatchState = _matchState };
            var msgs = _run.JokerManager.TriggerMatchStart(ctx);
            ToastSystem.Instance?.ShowMultiple(msgs);

            UpdateScoreboard();
            UpdateModifiersBox();
            UpdateMoodDisplay(profile);
            UpdateRoundLabel(round);
            UpdateModifiersBox();
            RebuildActiveJokersUI();

            if (_matchEndPanel != null) _matchEndPanel.SetActive(false);

            StartNewHand();
        }

        private void RebuildActiveJokersUI()
        {
            if (_activeJokersContainer == null || _spriteDb == null) return;
            for (int i = _activeJokersContainer.childCount - 1; i >= 0; i--)
                Destroy(_activeJokersContainer.GetChild(i).gameObject);

            if (_run.JokerManager.Equipped.Count == 0)
            {
                var emptyGo = new GameObject("NoJokersText");
                emptyGo.transform.SetParent(_activeJokersContainer, false);
                emptyGo.AddComponent<RectTransform>().sizeDelta = new Vector2(280, 56);
                var tmp = emptyGo.AddComponent<TextMeshProUGUI>();
                tmp.text = "Nenhum curinga equipado\n(visite a Loja do Boteco)";
                tmp.fontSize = 15;
                tmp.color = new Color(0.86f, 0.82f, 0.72f, 0.92f);
                tmp.alignment = TextAlignmentOptions.Left;
                return;
            }

            foreach (var joker in _run.JokerManager.Equipped)
            {
                var go = new GameObject("ActiveJoker_" + joker.Id);
                go.transform.SetParent(_activeJokersContainer, false);
                var rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(54, 72);
                var le = go.AddComponent<LayoutElement>();
                le.preferredWidth = 54; le.preferredHeight = 72;

                // White Balatro-style joker card frame
                var bgImg = go.AddComponent<Image>();
                if (_cardFaceBgSprite != null) { bgImg.sprite = _cardFaceBgSprite; bgImg.type = Image.Type.Sliced; }
                bgImg.color = Color.white;
                if (_holoMat != null) bgImg.material = _holoMat;

                var artGo = new GameObject("Art");
                artGo.transform.SetParent(go.transform, false);
                var artRT = artGo.AddComponent<RectTransform>();
                artRT.anchorMin = Vector2.zero; artRT.anchorMax = Vector2.one;
                artRT.offsetMin = new Vector2(4, 4); artRT.offsetMax = new Vector2(-4, -4);
                var img = artGo.AddComponent<Image>();
                img.sprite = _spriteDb.GetJokerSprite(joker.ImageKey);
                img.preserveAspect = true;
                if (_holoMat != null) img.material = _holoMat;
            }
        }

        private void StartNewHand()
        {
            _envidoCalled = false;
            var modifiers = _run.JokerManager.GetCombinedModifiers();
            _trucoEngine = new TrucoEngine(_matchState.IsPlayerMano, modifiers);
            _matchState.HandCount++;

            // Deal cards
            var shuffled = _run.PlayerDeck.GetShuffledCopy(_run.Rng);
            _playerHand.Clear();
            _opponentHand.Clear();
            for (int i = 0; i < 3 && i < shuffled.Count; i++) _playerHand.Add(shuffled[i]);
            for (int i = 3; i < 6 && i < shuffled.Count; i++) _opponentHand.Add(shuffled[i]);

            _playerTurn = _matchState.IsPlayerMano;
            ClearTrickSlots();
            RebuildPlayerHandUI();
            UpdateOpponentHandVisual();
            UpdateManoIndicator();
            UpdateTurnIndicator();
            UpdateStakeIndicator();
            UpdateActiveVazaHighlight();
            UpdateModifiersBox();
            UpdateActionButtons();

            if (!_playerTurn)
            {
                _aiCoroutine = StartCoroutine(AITurnRoutine());
            }
        }

        private void RebuildPlayerHandUI()
        {
            foreach (var cv in _playerCardViews)
            {
                if (cv != null) Destroy(cv.gameObject);
            }
            _playerCardViews.Clear();

            if (_cardPrefab == null || _playerHandContainer == null) return;

            for (int i = 0; i < _playerHand.Count; i++)
            {
                var go = Instantiate(_cardPrefab, _playerHandContainer);
                // Larger presence (+25%) + fan arc
                float mid = (_playerHand.Count - 1) * 0.5f;
                float offset = i - mid;
                var cv = go.GetComponent<CardView>();
                if (cv != null)
                {
                    cv.SetHandPose(1.25f, new Vector3(0, 0, -offset * 8.5f));
                    cv.Setup(_playerHand[i], _spriteDb, true);
                    cv.SetInteractable(true);
                    cv.OnClicked += OnPlayerCardClicked;
                    _playerCardViews.Add(cv);
                }
            }
        }

        private void OnPlayerCardClicked(CardView cardView)
        {
            if (!_playerTurn || _waitingForBetResponse || _waitingForEnvidoResponse) return;
            if (_trucoEngine.HandFinished) return;

            Card card = cardView.Card;
            _playerHand.Remove(card);
            cardView.OnClicked -= OnPlayerCardClicked;
            Destroy(cardView.gameObject);
            _playerCardViews.Remove(cardView);

            SoundManager.Instance?.PlayCardSlide();

            // Trigger card played joker hook
            var ctx = new JokerContext
            {
                RunManager = _run,
                TrucoEngine = _trucoEngine,
                MatchState = _matchState,
                PlayedCard = card
            };
            var msgs = _run.JokerManager.TriggerCardPlayed(ctx);
            ToastSystem.Instance?.ShowMultiple(msgs);
            UpdateModifiersBox();

            _trucoEngine.PlayCard(Side.Player, card);
            ShowCardInTrickSlot(Side.Player, card);
            UpdateEnvidoPreview();

            if (_trucoEngine.HandFinished)
            {
                OnHandFinished();
                return;
            }

            // Check if trick was just resolved
            var trick = _trucoEngine.Tricks[Mathf.Max(0, _trucoEngine.CurrentTrick - 1)];
            if (trick.PlayerCard != null && trick.OpponentCard != null && trick.Winner != TrickWinner.None)
            {
                TriggerTrickResolvedHooks(trick);
            }

            _playerTurn = false;
            UpdateTurnIndicator();
            UpdateActiveVazaHighlight();
            _aiCoroutine = StartCoroutine(AITurnRoutine());
        }

        private IEnumerator AITurnRoutine()
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(0.8f, 1.5f));

            if (_trucoEngine.HandFinished) yield break;

            // AI might call envido on first trick
            if (_trucoEngine.CurrentTrick == 0 && !_envidoCalled)
            {
                var envidoCall = _ai.ShouldInitiateEnvido(_opponentHand, 0);
                if (envidoCall.HasValue)
                {
                    _envidoCalled = true;
                    string callName = envidoCall.Value == EnvidoCallType.Flor ? "¡FLOR!" : 
                                      envidoCall.Value == EnvidoCallType.RealEnvido ? "¡REAL ENVIDO!" : "¡ENVIDO!";
                    ShowSpeech(callName);
                    SoundManager.Instance?.PlayEnvido();
                    ShowEnvidoResponseModal(envidoCall.Value);
                    yield break; // Wait for player response
                }
            }

            // AI might call truco
            var trucoProp = _ai.ShouldProposeTruco(_opponentHand, _trucoEngine);
            if (trucoProp.HasValue)
            {
                _trucoEngine.ProposeBet(Side.Opponent, trucoProp.Value);
                ShowSpeech(BetLevelInfo.GetDisplayName(trucoProp.Value));
                SoundManager.Instance?.PlayTrucoCall();
                ShowBetResponseModal(trucoProp.Value);
                yield break; // Wait for player response
            }

            // AI plays a card
            Card playerCardOnTable = null;
            var currentTrick = _trucoEngine.Tricks[_trucoEngine.CurrentTrick];
            if (currentTrick.PlayerCard != null) playerCardOnTable = currentTrick.PlayerCard;

            Card aiCard = _ai.ChooseCardToPlay(_opponentHand, playerCardOnTable, _trucoEngine);
            _opponentHand.Remove(aiCard);
            UpdateOpponentHandVisual();

            yield return new WaitForSeconds(0.3f);
            SoundManager.Instance?.PlayCardSlide();

            _trucoEngine.PlayCard(Side.Opponent, aiCard);
            ShowCardInTrickSlot(Side.Opponent, aiCard);

            if (_trucoEngine.HandFinished)
            {
                OnHandFinished();
                yield break;
            }

            var trickAfter = _trucoEngine.Tricks[Mathf.Max(0, _trucoEngine.CurrentTrick - 1)];
            if (trickAfter.PlayerCard != null && trickAfter.OpponentCard != null && trickAfter.Winner != TrickWinner.None)
            {
                TriggerTrickResolvedHooks(trickAfter);
            }

            _playerTurn = true;
            UpdateTurnIndicator();
            UpdateStakeIndicator();
            UpdateActiveVazaHighlight();
            UpdateActionButtons();
        }

        private void TriggerTrickResolvedHooks(TrickSlot trick)
        {
            var ctx = new JokerContext
            {
                RunManager = _run,
                TrucoEngine = _trucoEngine,
                MatchState = _matchState,
                ResolvedTrick = trick
            };
            var msgs = _run.JokerManager.TriggerTrickResolved(ctx);
            ToastSystem.Instance?.ShowMultiple(msgs);

            if (trick.Winner == TrickWinner.Player)
            {
                SoundManager.Instance?.PlayTrickWon();
                if (_run.FernetBuffActive)
                {
                    _run.AddCoins(1);
                    ToastSystem.Instance?.Show("+$1 moeda (Fernet)!");
                }
            }
            else if (trick.Winner == TrickWinner.Opponent)
            {
                SoundManager.Instance?.PlayTrickLost();
            }

            UpdateModifiersBox();
            UpdateTrickResultVisual(trick);
        }

        private void UpdateTrickResultVisual(TrickSlot trick)
        {
            int idx = -1;
            for (int i = 0; i < 3; i++)
            {
                if (_trucoEngine.Tricks[i] == trick) { idx = i; break; }
            }
            if (idx < 0) return;

            if (_vazaResultTexts != null && idx < _vazaResultTexts.Length && _vazaResultTexts[idx] != null)
            {
                var rt = _vazaResultTexts[idx];
                rt.gameObject.SetActive(true);
                if (trick.Winner == TrickWinner.Player)
                {
                    rt.text = "VOCÊ";
                    rt.color = new Color(0.35f, 0.96f, 0.55f);
                    if (_trickSlotsOpponent[idx] != null) _trickSlotsOpponent[idx].color = new Color(0.55f, 0.55f, 0.55f, 1f);
                }
                else if (trick.Winner == TrickWinner.Opponent)
                {
                    rt.text = "OSVALDO";
                    rt.color = new Color(1f, 0.35f, 0.35f);
                    if (_trickSlotsPlayer[idx] != null) _trickSlotsPlayer[idx].color = new Color(0.55f, 0.55f, 0.55f, 1f);
                }
                else
                {
                    rt.text = "PARDA";
                    rt.color = new Color(1f, 0.85f, 0.25f);
                }
            }
        }

        private void OnHandFinished()
        {
            Side winner = _trucoEngine.HandWinner ?? Side.Player;
            int pts = _trucoEngine.PointsAwarded;

            if (winner == Side.Player)
            {
                _matchState.PlayerScore += pts;
                _run.Stats.HandsWon++;

                var ctx = new JokerContext { RunManager = _run, TrucoEngine = _trucoEngine, MatchState = _matchState };
                var msgs = _run.JokerManager.TriggerHandWon(ctx);
                ToastSystem.Instance?.ShowMultiple(msgs);
            }
            else
            {
                _matchState.OpponentScore += pts;
            }

            // Mood transition
            var moodEvent = winner == Side.Player ? MatchMoodEvent.HandEnd : MatchMoodEvent.OpponentWonHand;
            var newMood = RivalConfig.EvaluateNextMood(_currentMood, _matchState.PlayerScore, _matchState.OpponentScore, _matchState.PointsToWin, moodEvent);
            if (newMood != _currentMood)
            {
                _currentMood = newMood;
                var round = _run.GetCurrentRound();
                var profile = RivalConfig.GetMoodProfile(newMood, round.IntensityBonus);
                _ai = new OpponentAI(profile.Personality, _run.Rng);
                UpdateMoodDisplay(profile);
                ShowSpeech(profile.TransitionSpeech);
            }

            UpdateScoreboard();
            UpdateModifiersBox();

            // Check match end
            if (_matchState.PlayerScore >= _matchState.PointsToWin)
            {
                StartCoroutine(ShowMatchEnd(true));
                return;
            }
            if (_matchState.OpponentScore >= _matchState.PointsToWin)
            {
                StartCoroutine(ShowMatchEnd(false));
                return;
            }

            // Next hand: alternate Mano
            _matchState.IsPlayerMano = !_matchState.IsPlayerMano;
            StartCoroutine(DelayedNextHand());
        }

        private IEnumerator DelayedNextHand()
        {
            yield return new WaitForSeconds(1.5f);
            StartNewHand();
        }

        private IEnumerator ShowMatchEnd(bool playerWon)
        {
            yield return new WaitForSeconds(1f);

            if (playerWon)
            {
                SoundManager.Instance?.PlayMatchVictory();
                if (_matchEndTitle != null) _matchEndTitle.text = "¡VICTORIA!";
                if (_matchEndDetails != null)
                {
                    var round = _run.GetCurrentRound();
                    _matchEndDetails.text = $"Conquistou {round.BarName}!\nRecompensa: +${round.RewardCoins} moedas";
                }
            }
            else
            {
                SoundManager.Instance?.PlayGameOver();
                if (_matchEndTitle != null) _matchEndTitle.text = "DERROTA";
                if (_matchEndDetails != null) _matchEndDetails.text = "Osvaldo venceu esta partida...";
            }

            if (_matchEndPanel != null) _matchEndPanel.SetActive(true);
        }

        private void OnMatchEndContinue()
        {
            bool playerWon = _matchState.PlayerScore >= _matchState.PointsToWin;
            if (_matchEndPanel != null) _matchEndPanel.SetActive(false);
            OnMatchFinished?.Invoke(playerWon);
        }

        // --- Envido / Truco UI ---
        private void OnPlayerEnvido()
        {
            if (_trucoEngine.CurrentTrick != 0 || _envidoCalled) return;
            _envidoCalled = true;
            SoundManager.Instance?.PlayEnvido();
            ShowSpeech("¡ENVIDO!");
            _run.Stats.TrucosCalled++;

            var mood = RivalConfig.EvaluateNextMood(_currentMood, _matchState.PlayerScore, _matchState.OpponentScore, _matchState.PointsToWin, MatchMoodEvent.PlayerCalledTruco);
            if (mood != _currentMood)
            {
                _currentMood = mood;
                var profile = RivalConfig.GetMoodProfile(mood, _run.GetCurrentRound().IntensityBonus);
                _ai = new OpponentAI(profile.Personality, _run.Rng);
                UpdateMoodDisplay(profile);
            }

            var response = _ai.RespondToEnvido(_opponentHand, EnvidoCallType.Envido);
            StartCoroutine(ProcessEnvidoResponse(response, EnvidoCallType.Envido, 2));
        }

        private void OnPlayerFlor()
        {
            if (_trucoEngine.CurrentTrick != 0 || _envidoCalled) return;
            var playerEnvido = EnvidoEngine.CalculateHandEnvido(_playerHand, _trucoEngine.Modifiers);
            if (!playerEnvido.IsFlor) { ToastSystem.Instance?.Show("Você não tem Flor!"); return; }

            _envidoCalled = true;
            SoundManager.Instance?.PlayEnvido();
            ShowSpeech("¡FLOR!");

            var response = _ai.RespondToEnvido(_opponentHand, EnvidoCallType.Flor);
            StartCoroutine(ProcessEnvidoResponse(response, EnvidoCallType.Flor, 3));
        }

        private IEnumerator ProcessEnvidoResponse(EnvidoResponseType response, EnvidoCallType call, int basePoints)
        {
            yield return new WaitForSeconds(1f);

            if (response == EnvidoResponseType.NoQuiero)
            {
                ShowSpeech("¡No quiero!");
                int pts = call == EnvidoCallType.Flor ? 3 : 1;
                _matchState.PlayerScore += pts;
                UpdateScoreboard();
                UpdateModifiersBox();
                ToastSystem.Instance?.Show($"Adversário recusou! +{pts} ponto(s)");
                if (_matchState.PlayerScore >= _matchState.PointsToWin)
                {
                    StartCoroutine(ShowMatchEnd(true));
                }
                yield break;
            }

            if (response == EnvidoResponseType.RealEnvido || response == EnvidoResponseType.Flor)
            {
                string raiseName = response == EnvidoResponseType.Flor ? "¡CONTRAFLOR!" : "¡REAL ENVIDO!";
                ShowSpeech(raiseName);
                basePoints = response == EnvidoResponseType.Flor ? 6 : 5;
            }
            else
            {
                ShowSpeech("¡Quiero!");
            }

            yield return new WaitForSeconds(0.5f);

            var playerEnvido = EnvidoEngine.CalculateHandEnvido(_playerHand, _trucoEngine.Modifiers);
            var opponentEnvido = EnvidoEngine.CalculateHandEnvido(_opponentHand);
            var contest = EnvidoEngine.ResolveContest(playerEnvido.Points, opponentEnvido.Points, _matchState.IsPlayerMano);

            if (contest.Winner == Side.Player)
            {
                _matchState.PlayerScore += basePoints;
                _run.Stats.HandsWon++;
                ToastSystem.Instance?.Show($"Envido ganho! {playerEnvido.Points} vs {opponentEnvido.Points} (+{basePoints} pts)");
            }
            else
            {
                _matchState.OpponentScore += basePoints;
                ToastSystem.Instance?.Show($"Envido perdido! {playerEnvido.Points} vs {opponentEnvido.Points}");
            }
            UpdateScoreboard();
            UpdateModifiersBox();

            if (_matchState.PlayerScore >= _matchState.PointsToWin)
            {
                StartCoroutine(ShowMatchEnd(true));
                yield break;
            }
            if (_matchState.OpponentScore >= _matchState.PointsToWin)
            {
                StartCoroutine(ShowMatchEnd(false));
            }
        }

        private void ShowEnvidoResponseModal(EnvidoCallType callType)
        {
            _waitingForEnvidoResponse = true;
            _pendingEnvidoCallType = callType;
            SetPlayerCardsInteractable(false);
            UpdateActionButtons();

            if (_envidoResponseTitle != null)
            {
                string name = callType == EnvidoCallType.Flor ? "¡FLOR!" :
                              callType == EnvidoCallType.RealEnvido ? "¡REAL ENVIDO!" : "¡ENVIDO!";
                _envidoResponseTitle.text = $"OSVALDO CANTOU {name}";
            }

            var playerEnvido = EnvidoEngine.CalculateHandEnvido(_playerHand, _trucoEngine.Modifiers);
            if (_btnRespondRealEnvido != null) _btnRespondRealEnvido.gameObject.SetActive(callType == EnvidoCallType.Envido);
            if (_btnRespondFlor != null) _btnRespondFlor.gameObject.SetActive(playerEnvido.IsFlor);

            if (_envidoResponseModal != null) _envidoResponseModal.SetActive(true);
        }

        private void RespondToEnvido(EnvidoResponseType response)
        {
            _waitingForEnvidoResponse = false;
            if (_envidoResponseModal != null) _envidoResponseModal.SetActive(false);
            SetPlayerCardsInteractable(true);

            if (response == EnvidoResponseType.NoQuiero)
            {
                int declinedPts = _pendingEnvidoCallType == EnvidoCallType.Flor ? 3 : 1;
                _matchState.OpponentScore += declinedPts;
                UpdateScoreboard();
                UpdateModifiersBox();
                string callLabel = _pendingEnvidoCallType == EnvidoCallType.Flor ? "a Flor" : "o Envido";
                ToastSystem.Instance?.Show($"Recusou {callLabel}. -{declinedPts} ponto(s).");

                if (_matchState.OpponentScore >= _matchState.PointsToWin)
                {
                    StartCoroutine(ShowMatchEnd(false));
                    return;
                }

                UpdateTurnIndicator();
                UpdateActionButtons();
                if (!_playerTurn)
                {
                    _aiCoroutine = StartCoroutine(AITurnRoutine());
                }
                return;
            }

            int basePoints = _pendingEnvidoCallType == EnvidoCallType.Flor ? 3 :
                             _pendingEnvidoCallType == EnvidoCallType.RealEnvido ? 3 : 2;
            if (response == EnvidoResponseType.RealEnvido) { ShowSpeech("¡REAL ENVIDO!"); basePoints = 5; }
            else if (response == EnvidoResponseType.Flor) { ShowSpeech("¡FLOR!"); basePoints = _pendingEnvidoCallType == EnvidoCallType.Flor ? 6 : 3; }
            else { ShowSpeech("¡Quiero!"); }

            var playerEnvido = EnvidoEngine.CalculateHandEnvido(_playerHand, _trucoEngine.Modifiers);
            var opponentEnvido = EnvidoEngine.CalculateHandEnvido(_opponentHand);
            var contest = EnvidoEngine.ResolveContest(playerEnvido.Points, opponentEnvido.Points, _matchState.IsPlayerMano);

            if (contest.Winner == Side.Player)
            {
                _matchState.PlayerScore += basePoints;
                ToastSystem.Instance?.Show($"Envido ganho! {playerEnvido.Points} vs {opponentEnvido.Points} (+{basePoints})");

                var mood = RivalConfig.EvaluateNextMood(_currentMood, _matchState.PlayerScore, _matchState.OpponentScore, _matchState.PointsToWin, MatchMoodEvent.PlayerWonEnvido);
                if (mood != _currentMood)
                {
                    _currentMood = mood;
                    var profile = RivalConfig.GetMoodProfile(mood, _run.GetCurrentRound().IntensityBonus);
                    _ai = new OpponentAI(profile.Personality, _run.Rng);
                    UpdateMoodDisplay(profile);
                }
            }
            else
            {
                _matchState.OpponentScore += basePoints;
                ToastSystem.Instance?.Show($"Envido perdido! {playerEnvido.Points} vs {opponentEnvido.Points}");
            }
            UpdateScoreboard();
            UpdateModifiersBox();

            if (_matchState.PlayerScore >= _matchState.PointsToWin)
            {
                StartCoroutine(ShowMatchEnd(true));
                return;
            }
            if (_matchState.OpponentScore >= _matchState.PointsToWin)
            {
                StartCoroutine(ShowMatchEnd(false));
                return;
            }

            UpdateTurnIndicator();
            UpdateStakeIndicator();
            UpdateActiveVazaHighlight();
            UpdateActionButtons();

            if (!_playerTurn)
            {
                _aiCoroutine = StartCoroutine(AITurnRoutine());
            }
        }

        private void OnPlayerTruco()
        {
            var nextBet = BetLevelInfo.GetNextBet(_trucoEngine.CurrentBet);
            if (!nextBet.HasValue) return;

            _trucoEngine.ProposeBet(Side.Player, nextBet.Value);
            SoundManager.Instance?.PlayTrucoCall();
            _run.Stats.TrucosCalled++;
            ShowSpeech(BetLevelInfo.GetDisplayName(nextBet.Value));

            var mood = RivalConfig.EvaluateNextMood(_currentMood, _matchState.PlayerScore, _matchState.OpponentScore, _matchState.PointsToWin, MatchMoodEvent.PlayerCalledTruco);
            if (mood != _currentMood)
            {
                _currentMood = mood;
                var profile = RivalConfig.GetMoodProfile(mood, _run.GetCurrentRound().IntensityBonus);
                _ai = new OpponentAI(profile.Personality, _run.Rng);
                UpdateMoodDisplay(profile);
            }

            StartCoroutine(AIRespondToTruco());
        }

        private IEnumerator AIRespondToTruco()
        {
            SetPlayerCardsInteractable(false);
            yield return new WaitForSeconds(1f);

            var response = _ai.RespondToTruco(_opponentHand, _trucoEngine, _trucoEngine.Modifiers);

            if (response == TrucoResponseType.NoQuiero)
            {
                ShowSpeech("¡No quiero!");
                _trucoEngine.DeclineBet(Side.Opponent);
                _run.Stats.BluffsSucceeded++;
                OnHandFinished();
                yield break;
            }

            if (response == TrucoResponseType.Retruco)
            {
                _trucoEngine.AcceptBet(Side.Opponent);
                _trucoEngine.ProposeBet(Side.Opponent, BetLevel.Retruco);
                ShowSpeech("¡RETRUCO!");
                SoundManager.Instance?.PlayTrucoCall();
                ShowBetResponseModal(BetLevel.Retruco);
                yield break;
            }

            if (response == TrucoResponseType.ValeCuatro)
            {
                _trucoEngine.AcceptBet(Side.Opponent);
                _trucoEngine.ProposeBet(Side.Opponent, BetLevel.ValeCuatro);
                ShowSpeech("¡VALE CUATRO!");
                SoundManager.Instance?.PlayTrucoCall();
                ShowBetResponseModal(BetLevel.ValeCuatro);
                yield break;
            }

            // Quiero
            ShowSpeech("¡Quiero!");
            _trucoEngine.AcceptBet(Side.Opponent);
            SetPlayerCardsInteractable(true);
            UpdateActionButtons();
        }

        private void OnPlayerValeCuatro()
        {
            if (_trucoEngine.CurrentBet < BetLevel.Retruco) return;
            _trucoEngine.ProposeBet(Side.Player, BetLevel.ValeCuatro);
            ShowSpeech("¡VALE CUATRO!");
            SoundManager.Instance?.PlayTrucoCall();
            StartCoroutine(AIRespondToTruco());
        }

        private void ShowBetResponseModal(BetLevel level)
        {
            _waitingForBetResponse = true;
            SetPlayerCardsInteractable(false);

            if (_betResponseTitle != null) _betResponseTitle.text = $"OSVALDO GRITOU {BetLevelInfo.GetDisplayName(level)}";
            if (_btnRetruco != null) _btnRetruco.gameObject.SetActive(level == BetLevel.Truco);
            if (_btnValeCuatro != null) _btnValeCuatro.gameObject.SetActive(level == BetLevel.Retruco);
            if (_betResponseModal != null) _betResponseModal.SetActive(true);
        }

        private void RespondToBet(bool accept, bool raise)
        {
            _waitingForBetResponse = false;
            if (_betResponseModal != null) _betResponseModal.SetActive(false);

            if (!accept)
            {
                _trucoEngine.DeclineBet(Side.Player);
                OnHandFinished();
                SoundManager.Instance?.PlayFold();
                return;
            }

            _trucoEngine.AcceptBet(Side.Player);

            if (raise && _trucoEngine.CurrentBet == BetLevel.Truco)
            {
                _trucoEngine.ProposeBet(Side.Player, BetLevel.Retruco);
                ShowSpeech("¡RETRUCO!");
                SoundManager.Instance?.PlayTrucoCall();
                StartCoroutine(AIRespondToTruco());
                return;
            }

            SetPlayerCardsInteractable(true);
            UpdateActionButtons();

            if (!_playerTurn)
            {
                _aiCoroutine = StartCoroutine(AITurnRoutine());
            }
        }

        private void OnPlayerFold()
        {
            SoundManager.Instance?.PlayFold();
            _trucoEngine.Fold(Side.Player);
            OnHandFinished();
        }

        // --- UI helpers ---
        private void ShowCardInTrickSlot(Side side, Card card)
        {
            int idx = _trucoEngine.CurrentTrick;
            // After resolution, CurrentTrick is incremented, so the card belongs to idx or idx-1
            for (int i = 0; i < 3; i++)
            {
                var trick = _trucoEngine.Tricks[i];
                if (side == Side.Player && trick.PlayerCard == card) { idx = i; break; }
                if (side == Side.Opponent && trick.OpponentCard == card) { idx = i; break; }
            }

            Image slot = side == Side.Player ? _trickSlotsPlayer[idx] : _trickSlotsOpponent[idx];
            if (slot != null && _spriteDb != null)
            {
                slot.sprite = _spriteDb.GetCardSprite(card.Suit, card.Value);
                slot.type = Image.Type.Simple;
                slot.preserveAspect = true;
                slot.color = Color.white;
                Transform targetPop = slot.transform;
                if (slot.transform.parent != null && slot.transform.parent.name == "CardFace")
                {
                    slot.transform.parent.gameObject.SetActive(true);
                    targetPop = slot.transform.parent;
                }
                else
                {
                    slot.gameObject.SetActive(true);
                }
                StartCoroutine(PopScaleRoutine(targetPop));
                Color burstCol = card.IsBravo()
                    ? new Color(1f, 0.85f, 0.2f)
                    : (side == Side.Player ? new Color(0.35f, 0.85f, 1f) : new Color(1f, 0.4f, 0.35f));
                CardParticleBurst.Instance?.BurstAt(targetPop as RectTransform, burstCol, card.IsBravo() ? 24 : 12);
            }
        }

        private void ClearTrickSlots()
        {
            var emptyColor = _emptySlotSprite != null ? new Color(1f, 1f, 1f, 0.85f) : new Color(0f, 0f, 0f, 0.25f);
            for (int i = 0; i < 3; i++)
            {
                if (_trickSlotsPlayer[i] != null)
                {
                    if (_trickSlotsPlayer[i].transform.parent != null && _trickSlotsPlayer[i].transform.parent.name == "CardFace")
                    {
                        _trickSlotsPlayer[i].transform.parent.gameObject.SetActive(false);
                    }
                    else
                    {
                        _trickSlotsPlayer[i].sprite = _emptySlotSprite;
                        _trickSlotsPlayer[i].type = _emptySlotSprite != null ? Image.Type.Sliced : Image.Type.Simple;
                        _trickSlotsPlayer[i].color = emptyColor;
                        _trickSlotsPlayer[i].gameObject.SetActive(true);
                    }
                }
                if (_trickSlotsOpponent[i] != null)
                {
                    if (_trickSlotsOpponent[i].transform.parent != null && _trickSlotsOpponent[i].transform.parent.name == "CardFace")
                    {
                        _trickSlotsOpponent[i].transform.parent.gameObject.SetActive(false);
                    }
                    else
                    {
                        _trickSlotsOpponent[i].sprite = _emptySlotSprite;
                        _trickSlotsOpponent[i].type = _emptySlotSprite != null ? Image.Type.Sliced : Image.Type.Simple;
                        _trickSlotsOpponent[i].color = emptyColor;
                        _trickSlotsOpponent[i].gameObject.SetActive(true);
                    }
                }
                if (_vazaResultTexts != null && i < _vazaResultTexts.Length && _vazaResultTexts[i] != null)
                {
                    _vazaResultTexts[i].text = "";
                    _vazaResultTexts[i].gameObject.SetActive(false);
                }
            }
            UpdateEnvidoPreview();
        }

        private void UpdateEnvidoPreview()
        {
            if (_envidoPreviewText == null || _trucoEngine == null) return;
            if (_playerHand.Count == 0) { _envidoPreviewText.text = ""; return; }
            var res = EnvidoEngine.CalculateHandEnvido(_playerHand, _trucoEngine.Modifiers);
            _envidoPreviewText.text = res.IsFlor ? $"¡FLOR! {res.Points} pts" : $"Envido: {res.Points} pts";
        }

        private void UpdateOpponentHandVisual()
        {
            if (_opponentHandCardBacks == null) return;
            for (int i = 0; i < _opponentHandCardBacks.Length; i++)
            {
                if (_opponentHandCardBacks[i] != null)
                    _opponentHandCardBacks[i].SetActive(i < _opponentHand.Count);
            }
        }

        private void UpdateScoreboard()
        {
            if (_playerScoreText != null) _playerScoreText.text = _matchState.PlayerScore.ToString();
            if (_opponentScoreText != null) _opponentScoreText.text = _matchState.OpponentScore.ToString();
            if (_pointsToWinText != null) _pointsToWinText.text = $"DISPUTA A {_matchState.PointsToWin} TENTOS";

            if (_playerMatches != null)
            {
                for (int i = 0; i < _playerMatches.Length; i++)
                    if (_playerMatches[i] != null) _playerMatches[i].SetActive(i < _matchState.PlayerScore);
            }
            if (_oppMatches != null)
            {
                for (int i = 0; i < _oppMatches.Length; i++)
                    if (_oppMatches[i] != null) _oppMatches[i].SetActive(i < _matchState.OpponentScore);
            }
        }

        private void UpdateModifiersBox()
        {
            if (_run == null) return;
            var round = _run.GetCurrentRound();
            if (_modBarNameText != null) _modBarNameText.text = round.BarName;
            if (_modCoinsText != null) _modCoinsText.text = $"${_run.Coins}";
            if (_deckCountText != null) _deckCountText.text = $"Cards: {_run.PlayerDeck.Size}/40";
            if (_modLivesIcons != null)
            {
                for (int i = 0; i < _modLivesIcons.Length; i++)
                {
                    if (_modLivesIcons[i] != null)
                        _modLivesIcons[i].color = i < _run.Lives
                            ? new Color(1f, 0.25f, 0.55f, 1f)
                            : new Color(0.25f, 0.20f, 0.22f, 0.45f);
                }
            }
        }

        private void UpdateActiveVazaHighlight()
        {
            if (_vazaBoxes == null || _trucoEngine == null) return;
            int active = Mathf.Clamp(_trucoEngine.CurrentTrick, 0, 2);
            for (int i = 0; i < _vazaBoxes.Length; i++)
            {
                if (_vazaBoxes[i] != null)
                {
                    bool isActive = (i == active);
                    _vazaBoxes[i].sprite = isActive ? _vazaActiveSprite : _vazaInactiveSprite;
                    _vazaBoxes[i].type = Image.Type.Sliced;
                    _vazaBoxes[i].color = Color.white;
                }
                if (_vazaActiveLabels != null && i < _vazaActiveLabels.Length && _vazaActiveLabels[i] != null)
                {
                    _vazaActiveLabels[i].SetActive(i == active);
                }
            }
        }

        private void UpdateMoodDisplay(MoodProfile profile)
        {
            if (_opponentNameText != null) _opponentNameText.text = RivalConfig.RivalName;
            Color moodColor = profile.Mood switch
            {
                OpponentMood.Calmo => new Color(0.4f, 0.85f, 0.45f),
                OpponentMood.Desconfiado => new Color(1f, 0.8f, 0.25f),
                OpponentMood.Irritado => new Color(1f, 0.32f, 0.32f),
                OpponentMood.Euforico => new Color(0.35f, 0.75f, 1f),
                _ => Color.white
            };
            if (_opponentMoodLabel != null)
            {
                _opponentMoodLabel.gameObject.SetActive(false);
            }
            if (_opponentMoodIcon != null && _moodSprites != null)
            {
                int idx = (int)profile.Mood;
                if (idx >= 0 && idx < _moodSprites.Length && _moodSprites[idx] != null)
                {
                    _opponentMoodIcon.sprite = _moodSprites[idx];
                    _opponentMoodIcon.gameObject.SetActive(true);
                }
            }
            if (_opponentFrame != null)
            {
                // Tint only the outline border if present, keeping the card background dark
                var outline = _opponentFrame.GetComponent<Outline>();
                if (outline != null) outline.effectColor = moodColor;
            }
        }

        private void UpdateRoundLabel(RoundChallenge round)
        {
            if (_roundLabel != null) _roundLabel.text = round.RoundTitle;
        }

        private void ShowSpeech(string text)
        {
            if (_speechBubbleText != null) _speechBubbleText.text = text;
            if (_speechBubblePanel != null)
            {
                _speechBubblePanel.SetActive(true);
                StartCoroutine(PopScaleRoutine(_speechBubblePanel.transform));
                StopCoroutine(nameof(HideSpeechAfterDelay));
                StartCoroutine(HideSpeechAfterDelay());
            }
            if (text.Contains("TRUCO") || text.Contains("ENVIDO") || text.Contains("FLOR") || text.Contains("RETRUCO") || text.Contains("VALE"))
            {
                if (_opponentFrame != null) StartCoroutine(ShakeRoutine(_opponentFrame.rectTransform));
                if (_shakeRoot != null) StartCoroutine(ScreenShakeRoutine(_shakeRoot, 0.25f, 12f));
                Color callColor = text.Contains("ENVIDO") ? new Color(0.30f, 0.78f, 1f)
                                : text.Contains("FLOR") ? new Color(0.82f, 0.45f, 1f)
                                : new Color(1.0f, 0.35f, 0.16f);
                ShowBigCallout(text, callColor);
            }
        }

        private void ShowBigCallout(string text, Color color)
        {
            if (_bigCalloutPanel == null || _bigCalloutText == null) return;
            _bigCalloutText.text = text;
            _bigCalloutText.color = color;
            _bigCalloutPanel.SetActive(true);
            StopCoroutine(nameof(BigCalloutRoutine));
            StartCoroutine(BigCalloutRoutine());
        }

        private IEnumerator BigCalloutRoutine()
        {
            var rt = _bigCalloutPanel.transform;
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.unscaledDeltaTime;
                float s = Mathf.Lerp(0.4f, 1.15f, t / 0.22f);
                rt.localScale = Vector3.one * s;
                yield return null;
            }
            rt.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(0.85f);
            _bigCalloutPanel.SetActive(false);
        }

        private IEnumerator ScreenShakeRoutine(RectTransform target, float duration, float magnitude)
        {
            Vector2 origPos = target.anchoredPosition;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float damper = 1f - (t / duration);
                target.anchoredPosition = origPos + UnityEngine.Random.insideUnitCircle * (magnitude * damper);
                yield return null;
            }
            target.anchoredPosition = origPos;
        }

        private IEnumerator PopScaleRoutine(Transform target)
        {
            if (target == null) yield break;
            float t = 0f;
            float dur = 0.18f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float p = t / dur;
                float s = Mathf.Sin(p * Mathf.PI) * 0.22f + 1f;
                target.localScale = Vector3.one * s;
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        private IEnumerator ShakeRoutine(RectTransform target)
        {
            if (target == null) yield break;
            Vector3 orig = target.localEulerAngles;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.unscaledDeltaTime;
                float angle = Mathf.Sin(t * 55f) * 4f * (1f - t / 0.25f);
                target.localEulerAngles = new Vector3(orig.x, orig.y, orig.z + angle);
                yield return null;
            }
            target.localEulerAngles = orig;
        }

        private IEnumerator HideSpeechAfterDelay()
        {
            yield return new WaitForSeconds(2.5f);
            if (_speechBubblePanel != null) _speechBubblePanel.SetActive(false);
        }

        private void UpdateManoIndicator()
        {
            if (_manoIndicatorText == null || _matchState == null) return;
            _manoIndicatorText.text = _matchState.IsPlayerMano ? "MANO: VOCÊ" : "MANO: OSVALDO";
            // Dark ink colors for high contrast on yellow notepad paper
            _manoIndicatorText.color = _matchState.IsPlayerMano
                ? new Color(0.11f, 0.15f, 0.23f)  // #1B263B navy ink
                : new Color(0.55f, 0.00f, 0.00f); // #8B0000 dark red ink
        }

        private void UpdateTurnIndicator()
        {
            if (_turnIndicator != null)
                _turnIndicator.text = _playerTurn ? "SUA VEZ" : "VEZ DO RIVAL";
        }

        private void UpdateStakeIndicator()
        {
            if (_trucoEngine == null) return;
            int pts = BetLevelInfo.GetAcceptedPoints(_trucoEngine.CurrentBet);
            if (_handStakeText != null)
            {
                _handStakeText.text = _trucoEngine.CurrentBet == BetLevel.None
                    ? "MÃO NORMAL (1 pt)"
                    : $"{BetLevelInfo.GetDisplayName(_trucoEngine.CurrentBet)} ({pts} pts)";
            }
            if (_trucoMultBadgeText != null)
            {
                _trucoMultBadgeText.text = $"{pts}x\nMULT";
            }
        }

        private void UpdateActionButtons()
        {
            bool canAct = _playerTurn && !_waitingForBetResponse && !_waitingForEnvidoResponse;
            bool canEnvido = _trucoEngine.CurrentTrick == 0 && !_envidoCalled && canAct;
            bool canTruco = BetLevelInfo.GetNextBet(_trucoEngine.CurrentBet).HasValue && _trucoEngine.LastBettor != Side.Player && canAct;

            var playerEnvido = _playerHand.Count > 0 ? EnvidoEngine.CalculateHandEnvido(_playerHand, _trucoEngine.Modifiers) : new EnvidoResult(0, null, false, "");

            if (_btnEnvido != null) _btnEnvido.interactable = canEnvido;
            if (_btnFlor != null)
            {
                _btnFlor.interactable = canEnvido && playerEnvido.IsFlor;
                _btnFlor.gameObject.SetActive(playerEnvido.IsFlor);
            }
            if (_btnTruco != null)
            {
                _btnTruco.interactable = canTruco;
                var trucoTxt = _btnTruco.GetComponentInChildren<TMP_Text>();
                if (trucoTxt != null)
                {
                    var nextBet = BetLevelInfo.GetNextBet(_trucoEngine.CurrentBet);
                    trucoTxt.text = nextBet.HasValue ? BetLevelInfo.GetDisplayName(nextBet.Value) : "¡VALE 4!";
                }
            }
            if (_btnFold != null) _btnFold.interactable = canAct;
        }

        private void SetPlayerCardsInteractable(bool interactable)
        {
            for (int i = 0; i < _playerCardViews.Count; i++)
            {
                _playerCardViews[i].SetInteractable(interactable);
            }
        }
    }
}
