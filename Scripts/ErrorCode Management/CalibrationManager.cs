using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArcadeLX.Manager {

    public class CalibrationManager : MonoBehaviour {

        [SerializeField] private AudioSource audioSource;

        [Header("References")]
        [SerializeField] private CommunicatorParent communicatorParent;
        [SerializeField] private CallibrationStatus calibrationStatus;
        [SerializeField] private GameExitManager gameExitManager;
        [SerializeField] private ErrorCodeManager errorCodeManager;

        [Header("Debugging (Read Only)")]
        [SerializeField] private bool hasCalibrated = false;
        [SerializeField] private bool skipCalibration;

        [Header("Exit Setting")]
        private int exitWaitTime = 20;
        [SerializeField] private TMP_Text countdownText;

        public static event Action OnCalibrationComplete;

        private Coroutine exitCountdownRoutine;
        private Coroutine startRoutine;

        private void Awake() {
            communicatorParent = FindAnyObjectByType<CommunicatorParent>();
            exitCountdownRoutine = null;
        }


        [ContextMenu("Start StartCalibration")]
        public void StartCalibration(int waitTime) {
            exitWaitTime = waitTime;
            Time.timeScale = 0;

            if(startRoutine != null)
                StopCoroutine(startRoutine);
            startRoutine = StartCoroutine(StartSequence());


            if(exitCountdownRoutine == null)                     // only making new coroutine if there is no other exit coroutine running
                exitCountdownRoutine = StartCoroutine(StartExitCountdown());
        }

        public void StopCalibration() {
            StopAllCoroutines();
            exitCountdownRoutine = null;
            startRoutine = null;
            gameObject.SetActive(false);
        }


        IEnumerator StartSequence() {
            yield return new WaitForSecondsRealtime(1);

            if (skipCalibration) {
                TutorialComplete();
                yield break;
            }

            while (IsSTillCalibrating()) {
                if (!communicatorParent.IsAbandoned && !hasCalibrated) {
                    errorCodeManager.OnErrorCodeFound(404);             // hard coded
                }

                yield return null;
            }

            TutorialComplete();


            bool IsSTillCalibrating() {
                return communicatorParent.IsAbandoned || !hasCalibrated;
            }
        }


        private IEnumerator StartExitCountdown() {
            int count = exitWaitTime;
            countdownText.text = count.ToString();

            yield return new WaitForSecondsRealtime(1);

            while (count > 0) {
                yield return new WaitForSecondsRealtime(1);

                count--;
                countdownText.text = count.ToString();

            }

            exitCountdownRoutine = null;

            gameExitManager.TriggerExitSequence();

        }

        void TutorialComplete() {
            StopAllCoroutines();
            gameObject.SetActive(false);
            Time.timeScale = 1;
            OnCalibrationComplete?.Invoke();
        }

        /// <summary>
        /// Use this in udp method for raising event
        /// </summary>
        /// <param name="isCalibrated"></param>
        public void SetCalibrated(bool isCalibrated) {
            if (isCalibrated) {
                StopCalibration();
                calibrationStatus.gameObject.SetActive(false);
            }
            else
                calibrationStatus.gameObject.SetActive(true);

            hasCalibrated = isCalibrated;
        }

    }

}