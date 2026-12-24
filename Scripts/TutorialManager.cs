using Arcadelx.Analytics;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ArcadeLX.Manager {

    public class TutorialManager : MonoBehaviour {

        [SerializeField] private bool skipTutorial;
        [SerializeField] private bool playOnStart = true;
        [SerializeField] private TutorialLanguage tutorialLanguage;

        [Header("Assets References")]
        [SerializeField] private ClipData[] clipDatas;
        [SerializeField] private Animator animator;
        [SerializeField] private AnimatorOverrideController animatorOverrideController;

        [Header("References")]
        [SerializeField] private Image[] stepImages;
        [SerializeField] private Sprite completeSprite;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private CallibrationStatus calibrationStatus;

        [Header("Debugging (Read Only)")]
        [SerializeField] private int currentClipNo;
        [SerializeField] private bool hasCalibrated = false;

        public static event Action OnTutorialCompleted;

        private void OnValidate() {
            SetClipImages();
        }

        private void Awake() {
            animator.runtimeAnimatorController = animatorOverrideController;
        }

        private void Start() {
            if (playOnStart) {
                StartTutorial();
            }
        }

#if UNITY_EDITOR
        void Update() {
            if (Keyboard.current.tabKey.wasPressedThisFrame) {
                hasCalibrated = true;
            }
        }
#endif

        [ContextMenu("Start Tutorial")]
        public void StartTutorial() {
            gameObject.SetActive(true);

            StartCoroutine(StartSequence());
        }

        IEnumerator StartSequence() {
            if (skipTutorial) {
                TutorialComplete();
                yield break;
            }

            if (clipDatas.Length <= currentClipNo) {
                TutorialComplete();
                yield break;
            }

            stepImages[currentClipNo].sprite = completeSprite;
            hintText.text = clipDatas[currentClipNo].AnimationMessage;

            ClipData clipData = clipDatas[currentClipNo];
            PlayClip(clipData, currentClipNo);

            audioSource.PlayOneShot(clipDatas[currentClipNo].GetAudioClip(tutorialLanguage));

            yield return new WaitForSeconds(clipDatas[currentClipNo].Duration);

            yield return new WaitUntil(() => hasCalibrated);

            currentClipNo++;
            StartCoroutine(StartSequence());
        }

        private void PlayClip(ClipData clipData, int index) {
            if (index == 0)
                return;

            Debug.Log($"Original Controller: {animator.runtimeAnimatorController.name}");
            Debug.Log($"Override Clip: {clipData.animationClip?.name}");

            animatorOverrideController["Main Animation"] = clipData.animationClip;
            animator.runtimeAnimatorController = animatorOverrideController;
            animator.Play("Main Animation", 0, 0f);
        }

        private void TutorialComplete() {
            gameObject.SetActive(false);
            OnTutorialCompleted?.Invoke();

            AnalyticsManager.LogEvent(GameAnalyticsEvent.GameStarted);
        }

        /// <summary>
        /// Use this in udp method for raising event
        /// </summary>
        /// <param name="isCalibrated"></param>
        public void SetCalibrated(bool isCalibrated) {
            if (isCalibrated)
                calibrationStatus.gameObject.SetActive(false);
            else
                calibrationStatus.gameObject.SetActive(true);

            hasCalibrated = isCalibrated;
        }

        private void SetClipImages() {
            for (int i = 0; i < stepImages.Length; i++) {
                stepImages[i].gameObject.SetActive(i < clipDatas.Length);
            }
        }
    }

}