using UnityEngine;

namespace ArcadeLX.Manager {

    [CreateAssetMenu(menuName = "ArcadeLX/Tutorial/ClipData")]
    public class ClipData : ScriptableObject {

        [System.Serializable]
        public class AudioClipData {
            public TutorialLanguage tutorialLanguage;
            public AudioClip audioClip;
        }

        public AnimationClip animationClip;
        public string AnimationMessage;
        public float Duration = 2;

        public AudioClipData[] audioClipsData;

        //public AudioClip GetAudioClip(TutorialLanguage language = TutorialLanguage.English) {
        //    foreach (AudioClipData audioClipData in audioClipsData) {
        //        if(language == audioClipData.tutorialLanguage) {
        //            return audioClipData.audioClip;
        //        }
        //    }

        //    return null;
        //}

        public AudioClip GetAudioClip() {
            TutorialLanguage language = IsHindi() ? TutorialLanguage.Hindi : TutorialLanguage.English;

            foreach (AudioClipData audioClipData in audioClipsData) {
                if (language == audioClipData.tutorialLanguage) {
                    return audioClipData.audioClip;
                }
            }

            return null;
        }

        private bool IsHindi() {
            return true;
        }

    }

    public enum TutorialLanguage {
        English,
        Hindi
    }

}