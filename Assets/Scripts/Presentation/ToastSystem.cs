using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Truco.Presentation
{
    public sealed class ToastSystem : MonoBehaviour
    {
        public static ToastSystem Instance { get; private set; }

        [SerializeField] private RectTransform _toastContainer;
        [SerializeField] private GameObject _toastPrefab;
        [SerializeField] private float _displayDuration = 1.8f;
        [SerializeField] private float _fadeDuration = 0.28f;
        [SerializeField] private int _maxSimultaneous = 3;

        private readonly Queue<string> _pendingMessages = new Queue<string>();
        private int _activeCount;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Show(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            _pendingMessages.Enqueue(message);
            TryDequeueNext();
        }

        public void ShowMultiple(List<string> messages)
        {
            if (messages == null) return;
            for (int i = 0; i < messages.Count; i++)
            {
                if (!string.IsNullOrEmpty(messages[i]))
                    _pendingMessages.Enqueue(messages[i]);
            }
            TryDequeueNext();
        }

        private void TryDequeueNext()
        {
            while (_activeCount < _maxSimultaneous && _pendingMessages.Count > 0)
            {
                string msg = _pendingMessages.Dequeue();
                StartCoroutine(ShowToast(msg));
            }
        }

        private IEnumerator ShowToast(string message)
        {
            if (_toastPrefab == null || _toastContainer == null) yield break;
            _activeCount++;

            GameObject obj = Instantiate(_toastPrefab, _toastContainer);
            var tmp = obj.GetComponentInChildren<TMP_Text>();
            if (tmp != null) tmp.text = message;

            var cg = obj.GetComponent<CanvasGroup>();
            if (cg == null) cg = obj.AddComponent<CanvasGroup>();

            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Clamp01(elapsed / _fadeDuration);
                yield return null;
            }
            cg.alpha = 1f;

            yield return new WaitForSecondsRealtime(_displayDuration);

            elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = 1f - Mathf.Clamp01(elapsed / _fadeDuration);
                yield return null;
            }

            Destroy(obj);
            _activeCount = Mathf.Max(0, _activeCount - 1);
            TryDequeueNext();
        }
    }
}
