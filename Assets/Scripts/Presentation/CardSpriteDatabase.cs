using System.Collections.Generic;
using Truco.Core;
using UnityEngine;

namespace Truco.Presentation
{
    [CreateAssetMenu(fileName = "CardSpriteDatabase", menuName = "Truco/Card Sprite Database")]
    public sealed class CardSpriteDatabase : ScriptableObject
    {
        [System.Serializable]
        public struct CardSpriteEntry
        {
            public Suit Suit;
            public int Value;
            public Sprite Sprite;
        }

        [System.Serializable]
        public struct JokerSpriteEntry
        {
            public string JokerId;
            public Sprite Sprite;
        }

        [SerializeField] private List<CardSpriteEntry> _cardSprites = new List<CardSpriteEntry>();
        [SerializeField] private List<JokerSpriteEntry> _jokerSprites = new List<JokerSpriteEntry>();
        [SerializeField] private Sprite _cardBack;
        [SerializeField] private Sprite _tableTexture;

        public Sprite CardBack => _cardBack;
        public Sprite TableTexture => _tableTexture;

        private Dictionary<(Suit, int), Sprite> _lookup;
        private Dictionary<string, Sprite> _jokerLookup;

        public Sprite GetCardSprite(Suit suit, int value)
        {
            BuildLookupIfNeeded();
            return _lookup.TryGetValue((suit, value), out var s) ? s : _cardBack;
        }

        public Sprite GetJokerSprite(string jokerId)
        {
            BuildJokerLookupIfNeeded();
            return _jokerLookup.TryGetValue(jokerId, out var s) ? s : null;
        }

        private void BuildLookupIfNeeded()
        {
            if (_lookup != null) return;
            _lookup = new Dictionary<(Suit, int), Sprite>(_cardSprites.Count);
            for (int i = 0; i < _cardSprites.Count; i++)
            {
                var e = _cardSprites[i];
                _lookup[(e.Suit, e.Value)] = e.Sprite;
            }
        }

        private void BuildJokerLookupIfNeeded()
        {
            if (_jokerLookup != null) return;
            _jokerLookup = new Dictionary<string, Sprite>(_jokerSprites.Count);
            for (int i = 0; i < _jokerSprites.Count; i++)
            {
                var e = _jokerSprites[i];
                if (!string.IsNullOrEmpty(e.JokerId))
                    _jokerLookup[e.JokerId] = e.Sprite;
            }
        }

        private void OnValidate()
        {
            _lookup = null;
            _jokerLookup = null;
        }
    }
}
