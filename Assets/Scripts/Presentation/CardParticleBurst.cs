using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Truco.Presentation
{
    public sealed class CardParticleBurst : MonoBehaviour
    {
        public static CardParticleBurst Instance { get; private set; }

        [SerializeField] private RectTransform _particleLayer;
        private Sprite _pixelSprite;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            // Create a crisp 4x4 white pixel sprite for particles
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            var cols = new Color[16];
            for (int i = 0; i < 16; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            _pixelSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
        }

        public void BurstAt(RectTransform target, Color primaryColor, int count = 16)
        {
            if (target == null || _particleLayer == null) return;
            Vector3 worldCenter = target.TransformPoint(target.rect.center);
            Vector2 localPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _particleLayer,
                RectTransformUtility.WorldToScreenPoint(Camera.main, worldCenter),
                Camera.main,
                out localPos);

            for (int i = 0; i < count; i++)
            {
                StartCoroutine(SpawnParticle(localPos, primaryColor));
            }
        }

        private IEnumerator SpawnParticle(Vector2 startPos, Color baseColor)
        {
            var go = new GameObject("P");
            go.transform.SetParent(_particleLayer, false);
            var rt = go.AddComponent<RectTransform>();
            float size = Random.Range(7f, 14f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = startPos;

            var img = go.AddComponent<Image>();
            img.sprite = _pixelSprite;
            img.raycastTarget = false;
            Color c = Color.Lerp(baseColor, new Color(1f, 0.92f, 0.45f, 1f), Random.Range(0f, 0.5f));
            img.color = c;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(140f, 340f);
            Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed + new Vector2(0f, 90f);
            float rotSpeed = Random.Range(-360f, 360f);
            float lifetime = Random.Range(0.45f, 0.75f);
            float elapsed = 0f;

            while (elapsed < lifetime)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / lifetime;
                vel.y -= 520f * Time.unscaledDeltaTime; // gravity
                rt.anchoredPosition += vel * Time.unscaledDeltaTime;
                rt.localEulerAngles += new Vector3(0, 0, rotSpeed * Time.unscaledDeltaTime);
                rt.localScale = Vector3.one * (1f - t * 0.5f);
                c.a = 1f - (t * t);
                img.color = c;
                yield return null;
            }

            Destroy(go);
        }
    }
}
