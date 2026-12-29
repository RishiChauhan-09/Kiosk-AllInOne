using PaymentManagement;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using DG.Tweening;
using Arcadelx.Analytics;
using ArcadeLX;

public class GameCompleteManager : MonoBehaviour
{
    [SerializeField] GameCompletePanel gameCompletePanel;
    [SerializeField] FinalCalorieReceiver finalCalorie;
    [SerializeField] private Image gameFinishInfoImage;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioDucking audioDucking;

    public enum GameFinishType
    {
        OutOfHealth,
        OutOfTime,
        OutOfBoost,
        Extra1,
        Extra2
    }

    [System.Serializable]
    private class GameFinishInfo
    {
        public GameFinishType gameFinishType;
        public Sprite sprite;
        public AudioClip audioClip;
    }

    [SerializeField] private bool showGameFinishInfoImage;
    [SerializeField] private List<GameFinishInfo> gameFinishInfos;

    public enum Modes
    {
        leftRightUDP,
        doubleHandsUDP,
        singleHandUDP,
        JumpUDP,
        swimming,
        boxing,
        JumpCrouchUDP,
        leftRightJumpCrouch
    }

    [System.Serializable]
    private class UDPModesNMaxCalories
    {
        public Modes mode;
        public float maxCalories;
    }

    [SerializeField] private List<UDPModesNMaxCalories> modesNMaxCalories;

    [Header("Settings")]
    public Modes currentMode = Modes.leftRightUDP;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    public void ShowGameCompletePanel(GameCompleteData gameCompleteData, GameFinishType gameFinishType)
    {
        AnalyticsManager.LogEvent(GameAnalyticsEvent.GameEnded);

        gameCompleteData.calorieLable = "Calories*";

        // initializing this before bcoz we want to unsub and sub and then wait
        finalCalorie.InitializeFinalCalorieReciever();

        Sprite gameOverInfoSprite = null;
        AudioClip selectedClip = null;

        bool gotSprite = false;

        foreach (GameFinishInfo finishInfo in gameFinishInfos)
        {
            if (gameFinishType == finishInfo.gameFinishType)
            {
                gameOverInfoSprite = finishInfo.sprite;
                gotSprite = true;
                selectedClip = finishInfo.audioClip;
                break;
            }
        }

        gameFinishInfoImage.sprite = gameOverInfoSprite;
        gameFinishInfoImage.gameObject.SetActive(true);

        gameObject.SetActive(true);
        audioSource.PlayOneShot(selectedClip);

        Sequence seq = DOTween.Sequence();

        if (showGameFinishInfoImage && gotSprite)
        {
            seq.Append(gameFinishInfoImage.rectTransform.SlideInUI(Vector2.left));
            seq.AppendInterval(1.5f);
            seq.Append(gameFinishInfoImage.rectTransform.SlideOutUI(Vector2.left));
            seq.AppendCallback(() =>
            {
                int finalCalories = finalCalorie.ReceiveCalories();
                gameCompleteData.caloriesBurned = finalCalories;

                gameCompleteData.fitnessLevel = CalculateFitnessLevel(finalCalories);
                gameCompleteData.fitnessLevel = Mathf.Clamp(gameCompleteData.fitnessLevel, 0.1f, 1f);

                gameCompletePanel.Show(gameCompleteData);
                gameCompletePanel.gameObject.SetActive(true);
            });

        }
        else
        {
            gameFinishInfoImage.gameObject.SetActive(false);

            seq.AppendInterval(.65f);
            seq.AppendCallback(() =>
            {
                int finalCalories = finalCalorie.ReceiveCalories();
                gameCompleteData.caloriesBurned = finalCalories;

                gameCompleteData.fitnessLevel = CalculateFitnessLevel(finalCalories);
                gameCompleteData.fitnessLevel = Mathf.Clamp(gameCompleteData.fitnessLevel, 0.1f, 1f);

                gameCompletePanel.Show(gameCompleteData);
                gameCompletePanel.gameObject.SetActive(true);
            });
        }


    }

    private float CalculateFitnessLevel(float currentCalories)
    {
        float maxCalories = 4;

        foreach (UDPModesNMaxCalories caloriesNModes in modesNMaxCalories)
        {
            if (caloriesNModes.mode == currentMode)
            {
                maxCalories = caloriesNModes.maxCalories;
            }
        }

        return Mathf.Clamp01(currentCalories / maxCalories);
    }

    [ContextMenu("Test Game Complete Panel")]
    private void TestGameCompletePanel() {
        ShowGameCompletePanel(new GameCompleteData(), GameFinishType.OutOfHealth);
    }
}



// Copy This -------------

// [SerializeField] GameCompleteManager gameCompleteManager;

// [SerializeField] GameCompleteData gameCompleteData = new GameCompleteData
//         {
//             score1Lable = "Score",
//             score1 = 00,
//             calorieLable = "Calories Burned",
//             caloriesBurned = 0,
//             score2Lable = "Score2",
//             score2 = 00,
//         };


// public void UpdateUI()
// {
//     gameCompleteData.score1 = GameManager.Instance.GetPlayerPosition();
//     gameCompleteData.caloriesBurned = FitnessStats.Instance.GetTotalCalories();
//     gameCompleteData.score2 = GameManager.Instance.totalDistance;
//     gameCompleteData.fitnessLevel = FitnessStats.Instance.GetFitnessScoreNormalized();

//     gameCompleteManager.ShowGameCompletePanel(gameCompleteData);
// }