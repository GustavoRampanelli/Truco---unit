using System.Collections;
using UnityEngine;

namespace Truco.Presentation
{
    public sealed class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [Header("BGM")]
        [SerializeField] private AudioClip _bgmMenu;
        [SerializeField] private AudioClip _bgmPartida;

        [Header("Volume")]
        [Range(0f, 1f)] [SerializeField] private float _masterVolume = 0.7f;
        [Range(0f, 1f)] [SerializeField] private float _sfxVolume = 0.6f;
        [Range(0f, 1f)] [SerializeField] private float _bgmVolume = 0.4f;

        private AudioSource _bgmSourceA;
        private AudioSource _bgmSourceB;
        private AudioSource _sfxSource;
        private bool _muted;
        private const int SampleRate = 44100;

        // Cached procedural clips
        private AudioClip _clipCardSlide;
        private AudioClip _clipTrucoCall;
        private AudioClip _clipCoin;
        private AudioClip _clipTrickWon;
        private AudioClip _clipTrickLost;
        private AudioClip _clipMatchVictory;
        private AudioClip _clipGameOver;
        private AudioClip _clipClick;
        private AudioClip _clipEnvido;
        private AudioClip _clipFold;

        public bool IsMuted => _muted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _bgmSourceA = gameObject.AddComponent<AudioSource>();
            _bgmSourceA.loop = true;
            _bgmSourceA.playOnAwake = false;

            _bgmSourceB = gameObject.AddComponent<AudioSource>();
            _bgmSourceB.loop = true;
            _bgmSourceB.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            GenerateAllClips();
        }

        private void GenerateAllClips()
        {
            _clipCardSlide = GenerateWave("CardSlide", 0.12f, WaveType.Triangle, 180f, 90f);
            _clipTrucoCall = GenerateMultiNote("TrucoCall", new[] { 440f, 554f, 659f }, 0.1f, WaveType.Sawtooth);
            _clipCoin = GenerateWave("Coin", 0.08f, WaveType.Sine, 987f, 1318f);
            _clipTrickWon = GenerateMultiNote("TrickWon", new[] { 523f, 659f, 784f }, 0.08f, WaveType.Triangle);
            _clipTrickLost = GenerateMultiNote("TrickLost", new[] { 392f, 330f }, 0.1f, WaveType.Sawtooth);
            _clipMatchVictory = GenerateMultiNote("MatchVictory", new[] { 523f, 587f, 659f, 784f, 1047f }, 0.09f, WaveType.Triangle);
            _clipGameOver = GenerateMultiNote("GameOver", new[] { 440f, 392f, 349f, 262f }, 0.15f, WaveType.Sawtooth);
            _clipClick = GenerateWave("Click", 0.04f, WaveType.Sine, 500f, 500f);
            _clipEnvido = GenerateMultiNote("Envido", new[] { 330f, 440f }, 0.08f, WaveType.Triangle);
            _clipFold = GenerateWave("Fold", 0.15f, WaveType.Sawtooth, 300f, 150f);
        }

        private enum WaveType { Sine, Square, Triangle, Sawtooth }

        private AudioClip GenerateWave(string clipName, float duration, WaveType wave, float freqStart, float freqEnd)
        {
            int samples = Mathf.CeilToInt(duration * SampleRate);
            var data = new float[samples];
            int fadeSamples = Mathf.CeilToInt(0.005f * SampleRate);

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float progress = (float)i / samples;
                float freq = Mathf.Lerp(freqStart, freqEnd, progress);
                float phase = t * freq;
                float value = wave switch
                {
                    WaveType.Sine => Mathf.Sin(2f * Mathf.PI * phase),
                    WaveType.Square => Mathf.Sin(2f * Mathf.PI * phase) >= 0f ? 1f : -1f,
                    WaveType.Triangle => 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f,
                    WaveType.Sawtooth => 2f * (phase - Mathf.Floor(phase)) - 1f,
                    _ => 0f
                };

                // Envelope: fade in/out
                float envelope = 1f;
                if (i < fadeSamples) envelope = (float)i / fadeSamples;
                else if (i > samples - fadeSamples) envelope = (float)(samples - i) / fadeSamples;

                data[i] = value * 0.5f * envelope;
            }

            var clip = AudioClip.Create(clipName, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateMultiNote(string clipName, float[] frequencies, float noteLength, WaveType wave)
        {
            int samplesPerNote = Mathf.CeilToInt(noteLength * SampleRate);
            int totalSamples = samplesPerNote * frequencies.Length;
            var data = new float[totalSamples];
            int fadeSamples = Mathf.CeilToInt(0.005f * SampleRate);

            for (int n = 0; n < frequencies.Length; n++)
            {
                float freq = frequencies[n];
                int offset = n * samplesPerNote;
                for (int i = 0; i < samplesPerNote; i++)
                {
                    float t = (float)i / SampleRate;
                    float phase = t * freq;
                    float value = wave switch
                    {
                        WaveType.Sine => Mathf.Sin(2f * Mathf.PI * phase),
                        WaveType.Square => Mathf.Sin(2f * Mathf.PI * phase) >= 0f ? 1f : -1f,
                        WaveType.Triangle => 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f,
                        WaveType.Sawtooth => 2f * (phase - Mathf.Floor(phase)) - 1f,
                        _ => 0f
                    };

                    float envelope = 1f;
                    if (i < fadeSamples) envelope = (float)i / fadeSamples;
                    else if (i > samplesPerNote - fadeSamples) envelope = (float)(samplesPerNote - i) / fadeSamples;

                    data[offset + i] = value * 0.5f * envelope;
                }
            }

            var clip = AudioClip.Create(clipName, totalSamples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Public SFX methods
        public void PlayCardSlide() => PlaySFX(_clipCardSlide);
        public void PlayTrucoCall() => PlaySFX(_clipTrucoCall);
        public void PlayCoin() => PlaySFX(_clipCoin);
        public void PlayTrickWon() => PlaySFX(_clipTrickWon);
        public void PlayTrickLost() => PlaySFX(_clipTrickLost);
        public void PlayMatchVictory() => PlaySFX(_clipMatchVictory);
        public void PlayGameOver() => PlaySFX(_clipGameOver);
        public void PlayClick() => PlaySFX(_clipClick);
        public void PlayEnvido() => PlaySFX(_clipEnvido);
        public void PlayFold() => PlaySFX(_clipFold);

        private void PlaySFX(AudioClip clip)
        {
            if (_muted || clip == null) return;
            _sfxSource.PlayOneShot(clip, _sfxVolume * _masterVolume);
        }

        // BGM
        public void PlayMenuBGM() => CrossfadeTo(_bgmMenu);
        public void PlayPartidaBGM() => CrossfadeTo(_bgmPartida);
        public void StopBGM() => CrossfadeTo(null);

        private Coroutine _crossfadeRoutine;

        private void CrossfadeTo(AudioClip target)
        {
            if (_crossfadeRoutine != null) StopCoroutine(_crossfadeRoutine);
            _crossfadeRoutine = StartCoroutine(CrossfadeCoroutine(target));
        }

        private IEnumerator CrossfadeCoroutine(AudioClip target)
        {
            float duration = 1f;
            AudioSource fadeOut = _bgmSourceA.isPlaying ? _bgmSourceA : _bgmSourceB;
            AudioSource fadeIn = fadeOut == _bgmSourceA ? _bgmSourceB : _bgmSourceA;

            if (target != null)
            {
                fadeIn.clip = target;
                fadeIn.volume = 0f;
                fadeIn.Play();
            }

            float elapsed = 0f;
            float startVol = fadeOut.volume;
            float targetVol = _muted ? 0f : _bgmVolume * _masterVolume;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                fadeOut.volume = Mathf.Lerp(startVol, 0f, t);
                if (target != null) fadeIn.volume = Mathf.Lerp(0f, targetVol, t);
                yield return null;
            }

            fadeOut.Stop();
            fadeOut.volume = 0f;
            if (target != null) fadeIn.volume = targetVol;
        }

        public void ToggleMute()
        {
            _muted = !_muted;
            if (_muted)
            {
                _bgmSourceA.volume = 0f;
                _bgmSourceB.volume = 0f;
            }
            else
            {
                float vol = _bgmVolume * _masterVolume;
                if (_bgmSourceA.isPlaying) _bgmSourceA.volume = vol;
                if (_bgmSourceB.isPlaying) _bgmSourceB.volume = vol;
            }
        }
    }
}
