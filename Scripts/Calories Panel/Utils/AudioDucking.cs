using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcadeLX {
    public class AudioDucking : MonoBehaviour {

        public static AudioDucking Instance { get; private set; }

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)]
        private float duckVolume = 0.25f;

        [SerializeField]
        private float fadeDuration = 0.3f;

        private readonly Dictionary<AudioSource, float> audioSources = new();

        private readonly HashSet<AudioSource> prioritySources = new();

        private Coroutine duckCoroutine;

        private float currentMultiplier = 1f;

        private void Awake() {

            if (Instance != null && Instance != this) {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            DontDestroyOnLoad(gameObject);

            FindAllAudioSources();

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy() {

            if (Instance != this)
                return;

            SceneManager.sceneLoaded -= OnSceneLoaded;

            Instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
            FindAllAudioSources();
        }

        private void FindAllAudioSources() {

            AudioSource[] sources =
                Resources.FindObjectsOfTypeAll<AudioSource>();

            foreach (AudioSource source in sources) {

                if (source == null)
                    continue;

                if (!source.gameObject.scene.IsValid() ||
                    !source.gameObject.scene.isLoaded)
                    continue;

                if (source.transform.IsChildOf(transform))
                    continue;

                if (audioSources.ContainsKey(source))
                    continue;

                audioSources.Add(source, source.volume);

                // Apply current ducking if a priority sound is already playing.
                source.volume = source.volume * currentMultiplier;
            }

            Debug.Log($"AudioDucking: Found {audioSources.Count} AudioSources.");
        }

        public void PlayPrioritySound(AudioSource prioritySource, AudioClip clip) {

            if (prioritySource == null || clip == null)
                return;

            // Exclude priority audio from ducking.
            prioritySources.Add(prioritySource);

            // Stop previous playback if necessary.
            prioritySource.Stop();

            prioritySource.clip = clip;
            prioritySource.Play();

            if (duckCoroutine != null)
                StopCoroutine(duckCoroutine);

            duckCoroutine = StartCoroutine(HandleDucking());
        }

        private IEnumerator HandleDucking() {

            // Reduce all normal audio.
            yield return FadeVolume(duckVolume);

            // Wait until every priority sound finishes.
            while (true) {

                prioritySources.RemoveWhere(source =>
                    source == null || !source.isPlaying
                );

                if (prioritySources.Count == 0)
                    break;

                yield return null;
            }

            // Restore normal audio.
            yield return FadeVolume(1f);

            duckCoroutine = null;
        }

        private IEnumerator FadeVolume(float targetMultiplier) {

            float startMultiplier = currentMultiplier;
            float elapsed = 0f;

            while (elapsed < fadeDuration) {

                elapsed += Time.unscaledDeltaTime;

                float t = fadeDuration > 0f
                    ? Mathf.Clamp01(elapsed / fadeDuration)
                    : 1f;

                currentMultiplier = Mathf.Lerp(
                    startMultiplier,
                    targetMultiplier,
                    t
                );

                UpdateAllVolumes();

                yield return null;
            }

            currentMultiplier = targetMultiplier;

            UpdateAllVolumes();
        }

        private void UpdateAllVolumes() {

            foreach (var pair in audioSources) {

                AudioSource source = pair.Key;

                if (source == null)
                    continue;

                if (prioritySources.Contains(source))
                    continue;

                source.volume = pair.Value * currentMultiplier;
            }
        }

        public void RefreshAudioSources() {
            FindAllAudioSources();
        }
    }

}