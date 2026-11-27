using System.Collections;
using Truco.Core;
using Truco.Roguelike;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Truco.Presentation
{
    public sealed class GameFlowController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject _titlePanel;
        [SerializeField] private GameObject _gamePanel;
        [SerializeField] private GameObject _shopPanel;
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private GameObject _runWonPanel;

        [Header("Title")]
        [SerializeField] private Button _btnNewGame;
        [SerializeField] private Button _btnTutorial;
        [SerializeField] private Button _btnRules;
        [SerializeField] private Button _btnToggleSound;
        [SerializeField] private TMP_Text _soundToggleLabel;

        [Header("Tutorial Modal")]
        [SerializeField] private GameObject _tutorialModal;
        [SerializeField] private Button _btnCloseTutorial;
        [SerializeField] private Button[] _tutorialTabButtons;
        [SerializeField] private GameObject[] _tutorialPages;

        [Header("Rules Modal")]
        [SerializeField] private GameObject _rulesModal;
        [SerializeField] private Button _btnCloseRules;

        [Header("Pause")]
        [SerializeField] private GameObject _pauseModal;
        [SerializeField] private Button _btnTablePause;
        [SerializeField] private Button _btnResume;
        [SerializeField] private Button _btnPauseRules;
        [SerializeField] private Button _btnPauseSound;
        [SerializeField] private TMP_Text _pauseSoundLabel;
        [SerializeField] private Button _btnQuitToTitle;

        [Header("Game Over")]
        [SerializeField] private TMP_Text _gameOverStats;
        [SerializeField] private Button _btnGameOverRestart;

        [Header("Run Won")]
        [SerializeField] private TMP_Text _runWonStats;
        [SerializeField] private Button _btnRunWonRestart;

        [Header("Controllers")]
        [SerializeField] private TableController _tableController;
        [SerializeField] private ShopController _shopController;
        [SerializeField] private CardSpriteDatabase _spriteDb;

        private RunManager _run;
        private InputAction _pauseAction;
        private bool _rulesOpenedFromPause;

        private void Awake()
        {
            _run = new RunManager();

            _pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            _pauseAction.performed += _ => TogglePause();
            _pauseAction.Enable();

            SetupButtons();
        }

        private void Start()
        {
            if (_tableController != null) _tableController.Initialize(_run);
            if (_shopController != null) _shopController.Initialize(_run);

            _tableController.OnMatchFinished += OnMatchFinished;
            _shopController.OnContinue += OnShopContinue;

            ShowTitle();
        }

        private void SetupButtons()
        {
            _btnNewGame?.onClick.AddListener(StartNewRun);
            _btnTutorial?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.PlayClick();
                if (_tutorialModal != null) _tutorialModal.SetActive(true);
                ShowTutorialTab(0);
            });
            _btnRules?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.PlayClick();
                _rulesOpenedFromPause = false;
                if (_rulesModal != null) _rulesModal.SetActive(true);
            });
            _btnToggleSound?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.ToggleMute();
                UpdateSoundLabel();
            });
            _btnCloseTutorial?.onClick.AddListener(() =>
            {
                if (_tutorialModal != null) _tutorialModal.SetActive(false);
            });
            _btnCloseRules?.onClick.AddListener(() =>
            {
                if (_rulesModal != null) _rulesModal.SetActive(false);
                if (_rulesOpenedFromPause && _pauseModal != null)
                {
                    _pauseModal.SetActive(true);
                    _rulesOpenedFromPause = false;
                }
            });
            _btnResume?.onClick.AddListener(() =>
            {
                if (_pauseModal != null) _pauseModal.SetActive(false);
            });
            _btnPauseRules?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.PlayClick();
                _rulesOpenedFromPause = true;
                if (_pauseModal != null) _pauseModal.SetActive(false);
                if (_rulesModal != null) _rulesModal.SetActive(true);
            });
            _btnPauseSound?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.ToggleMute();
                UpdateSoundLabel();
            });
            _btnTablePause?.onClick.AddListener(() =>
            {
                SoundManager.Instance?.PlayClick();
                TogglePause();
            });
            _btnQuitToTitle?.onClick.AddListener(() =>
            {
                if (_pauseModal != null) _pauseModal.SetActive(false);
                ShowTitle();
            });
            _btnGameOverRestart?.onClick.AddListener(StartNewRun);
            _btnRunWonRestart?.onClick.AddListener(StartNewRun);

            if (_tutorialTabButtons != null)
            {
                for (int i = 0; i < _tutorialTabButtons.Length; i++)
                {
                    int tabIdx = i;
                    _tutorialTabButtons[i]?.onClick.AddListener(() => ShowTutorialTab(tabIdx));
                }
            }
        }

        private void ShowTutorialTab(int index)
        {
            if (_tutorialPages == null) return;
            for (int i = 0; i < _tutorialPages.Length; i++)
            {
                if (_tutorialPages[i] != null) _tutorialPages[i].SetActive(i == index);
            }
        }

        private void ShowTitle()
        {
            SetActivePanel(_titlePanel);
            SoundManager.Instance?.PlayMenuBGM();
            UpdateSoundLabel();
        }

        private void StartNewRun()
        {
            SoundManager.Instance?.PlayClick();
            _run.Reset();
            _run.Shop.Restock();

            // Show first shop
            _run.State = RunState.ShopPreMatch;
            SetActivePanel(_shopPanel);
            _shopController.RefreshShop();
            SoundManager.Instance?.PlayMenuBGM();
        }

        private void OnShopContinue()
        {
            _run.AdvanceToNextMatch();
            SetActivePanel(_gamePanel);
            _tableController.StartMatch();
            SoundManager.Instance?.PlayPartidaBGM();
        }

        private void OnMatchFinished(bool playerWon)
        {
            if (playerWon)
            {
                var (runWon, reward) = _run.HandleMatchVictory();
                if (runWon)
                {
                    ShowRunWon();
                    return;
                }
                // Go to shop
                SetActivePanel(_shopPanel);
                _shopController.RefreshShop();
                SoundManager.Instance?.PlayMenuBGM();
            }
            else
            {
                var (gameOver, livesLeft) = _run.HandleMatchDefeat();
                if (gameOver)
                {
                    ShowGameOver();
                    return;
                }
                // Retry at shop
                SetActivePanel(_shopPanel);
                _shopController.RefreshShop();
                SoundManager.Instance?.PlayMenuBGM();
            }
        }

        private void ShowGameOver()
        {
            SetActivePanel(_gameOverPanel);
            SoundManager.Instance?.PlayGameOver();
            SoundManager.Instance?.StopBGM();

            if (_gameOverStats != null)
            {
                _gameOverStats.text = $"Partidas Vencidas: {_run.Stats.MatchesWon}\n" +
                                      $"Mãos Ganhas: {_run.Stats.HandsWon}\n" +
                                      $"Trucos Gritados: {_run.Stats.TrucosCalled}\n" +
                                      $"Blefes Aceitos: {_run.Stats.BluffsSucceeded}\n" +
                                      $"Moedas Totais: ${_run.Stats.CoinsEarned}";
            }
        }

        private void ShowRunWon()
        {
            SetActivePanel(_runWonPanel);
            SoundManager.Instance?.PlayMatchVictory();

            if (_runWonStats != null)
            {
                _runWonStats.text = $"¡CAMPEÓN DEL BOTECO!\n\n" +
                                    $"Partidas Vencidas: {_run.Stats.MatchesWon}\n" +
                                    $"Mãos Ganhas: {_run.Stats.HandsWon}\n" +
                                    $"Trucos Gritados: {_run.Stats.TrucosCalled}\n" +
                                    $"Moedas Totais: ${_run.Stats.CoinsEarned}";
            }
        }

        private void TogglePause()
        {
            if (_run.State == RunState.Title || _run.State == RunState.GameOver || _run.State == RunState.RunWon) return;
            if (_pauseModal == null) return;

            bool isVisible = _pauseModal.activeSelf;
            _pauseModal.SetActive(!isVisible);
        }

        private void SetActivePanel(GameObject activePanel)
        {
            if (_titlePanel != null) _titlePanel.SetActive(_titlePanel == activePanel);
            if (_gamePanel != null) _gamePanel.SetActive(_gamePanel == activePanel);
            if (_shopPanel != null) _shopPanel.SetActive(_shopPanel == activePanel);
            if (_gameOverPanel != null) _gameOverPanel.SetActive(_gameOverPanel == activePanel);
            if (_runWonPanel != null) _runWonPanel.SetActive(_runWonPanel == activePanel);

            if (_tutorialModal != null) _tutorialModal.SetActive(false);
            if (_rulesModal != null) _rulesModal.SetActive(false);
            if (_pauseModal != null) _pauseModal.SetActive(false);
            _rulesOpenedFromPause = false;
        }

        private void UpdateSoundLabel()
        {
            bool muted = SoundManager.Instance != null && SoundManager.Instance.IsMuted;
            string label = muted ? "Som: OFF" : "Som: ON";
            if (_soundToggleLabel != null) _soundToggleLabel.text = label;
            if (_pauseSoundLabel != null) _pauseSoundLabel.text = label;
        }

        private void OnDestroy()
        {
            _pauseAction?.Disable();
            _pauseAction?.Dispose();
        }
    }
}
