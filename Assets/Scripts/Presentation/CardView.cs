using System;
using Truco.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Truco.Presentation
{
    public sealed class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private UnityEngine.UI.Image _cardImage;
        [SerializeField] private UnityEngine.UI.Image _cardBg;
        [SerializeField] private TMP_Text _powerBadge;
        [SerializeField] private UnityEngine.UI.Image _glowBorder;
        [SerializeField] private Material _fireBorderMat;
        [SerializeField] private Material _holoMat;

        private Card _card;
        private bool _faceUp = true;
        private bool _interactable = true;
        private bool _isHovered;
        private Vector3 _baseScale = Vector3.one;
        private Vector3 _targetScale = Vector3.one;
        private Vector3 _baseEuler;
        private Vector3 _targetEuler;
        private float _targetLiftY;
        private float _idlePhase;
        private RectTransform _rect;

        public Card Card => _card;
        public event Action<CardView> OnClicked;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _idlePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
        }

        public void SetHandPose(float scale, Vector3 eulerAngles)
        {
            _baseScale = Vector3.one * scale;
            _targetScale = _baseScale;
            _baseEuler = eulerAngles;
            _targetEuler = eulerAngles;
            if (_rect != null)
            {
                _rect.localScale = _baseScale;
                _rect.localEulerAngles = _baseEuler;
            }
        }

        private void Update()
        {
            if (_rect == null) return;
            _rect.localScale = Vector3.Lerp(_rect.localScale, _targetScale, Time.unscaledDeltaTime * 14f);
            _rect.localRotation = Quaternion.Lerp(_rect.localRotation, Quaternion.Euler(_targetEuler), Time.unscaledDeltaTime * 14f);

            // Subtle Balatro-style idle float + hover lift
            float idleBob = (_interactable && !_isHovered) ? Mathf.Sin(Time.unscaledTime * 2.2f + _idlePhase) * 3.5f : 0f;
            float goalY = _targetLiftY + idleBob;

            if (_cardImage != null)
            {
                var artPos = _cardImage.rectTransform.anchoredPosition;
                artPos.y = Mathf.Lerp(artPos.y, goalY, Time.unscaledDeltaTime * 14f);
                _cardImage.rectTransform.anchoredPosition = artPos;
            }
            if (_cardBg != null)
            {
                var bgPos = _cardBg.rectTransform.anchoredPosition;
                bgPos.y = Mathf.Lerp(bgPos.y, goalY, Time.unscaledDeltaTime * 14f);
                _cardBg.rectTransform.anchoredPosition = bgPos;
            }
        }

        public void Setup(Card card, CardSpriteDatabase db, bool faceUp = true)
        {
            _card = card;
            _faceUp = faceUp;

            if (_cardImage != null)
            {
                _cardImage.sprite = faceUp ? db.GetCardSprite(card.Suit, card.Value) : db.CardBack;
                _cardImage.preserveAspect = true;
            }

            if (_cardBg != null)
            {
                _cardBg.gameObject.SetActive(faceUp);
            }

            if (_powerBadge != null)
            {
                if (faceUp)
                {
                    _powerBadge.text = card.GetBaseTrucoPower().ToString();
                    _powerBadge.gameObject.SetActive(true);
                }
                else
                {
                    _powerBadge.gameObject.SetActive(false);
                }
            }

            if (_glowBorder != null)
            {
                bool bravo = faceUp && card.IsBravo();
                _glowBorder.gameObject.SetActive(bravo);
                if (bravo)
                {
                    _glowBorder.color = new Color(1f, 0.84f, 0.2f, 0.95f);
                    if (_fireBorderMat != null) _glowBorder.material = _fireBorderMat;
                }
            }
            if (_cardBg != null && _holoMat != null)
            {
                _cardBg.material = (faceUp && (card.IsBravo() || card.Modifiers.ExtraPower > 0)) ? _holoMat : null;
            }
        }

        public void SetInteractable(bool interactable)
        {
            _interactable = interactable;
            if (!interactable && _isHovered)
            {
                _isHovered = false;
                _targetScale = _baseScale;
                _targetEuler = _baseEuler;
                _targetLiftY = 0f;
            }
        }

        public void Flip(bool faceUp, CardSpriteDatabase db)
        {
            _faceUp = faceUp;
            if (_cardImage != null)
            {
                _cardImage.sprite = faceUp ? db.GetCardSprite(_card.Suit, _card.Value) : db.CardBack;
            }
            if (_cardBg != null) _cardBg.gameObject.SetActive(faceUp);
            if (_powerBadge != null) _powerBadge.gameObject.SetActive(faceUp);
            if (_glowBorder != null) _glowBorder.gameObject.SetActive(faceUp && _card.IsBravo());
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_interactable) return;
            _isHovered = true;
            _targetScale = _baseScale * 1.14f;
            _targetEuler = new Vector3(-12f, 8f, 0f); // Fake 3D Balatro tilt on hover
            _targetLiftY = 22f;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _targetScale = _baseScale;
            _targetEuler = _baseEuler;
            _targetLiftY = 0f;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactable) return;
            SoundManager.Instance?.PlayClick();
            OnClicked?.Invoke(this);
        }
    }
}
