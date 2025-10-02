using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;


public class DeadScreen : MonoBehaviour
{
    public TMP_Text startingGoldText;
    public TMP_Text addToStartingGoldText;

    public GameObject highScoreText;
    public TMP_Text highScoreValue;

    public TMP_Text progressPercentHandleText;

    public Slider progressSlider;

    public TMP_Text levelText;
    public TMP_Text ScoreLevelSliderText;
    public Slider ScoreLevelSlider;

    public Button menuButton;
    public Button retryButton;
    public TMP_Text pointsText;

    public AnimationCurve showScore;
    public AnimationCurve retryButtonEase;


    private static int[] levelReachPoints = new[] { 100, 200, 300, 400, 500, 700, 1000, 1450, 999999 };

    private void Awake()
    {
        StartAnimation();
    }

    private async void StartAnimation()
    {
        highScoreText.gameObject.SetActive(false);
        highScoreValue.text = string.Empty;
        progressPercentHandleText.text = "0%";
        startingGoldText.text = string.Empty;
        addToStartingGoldText.text = string.Empty;
        startingGoldText.alpha = 0;
        addToStartingGoldText.alpha = 0;
        
        progressSlider.GetComponentInParent<CanvasGroup>().alpha = 0;

        try
        {
            // await UniTask.Delay(500, DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, destroyCancellationToken);
            
            //calculate score text, animation of number increased
            
            await DOTween.To(() => 0, x =>
            {
                pointsText.text = $"Score : ${x:N0}";
                //show hight score if so
                TryToShowHithScore(x);
                //calculate level, with slider moving level by level with animation
                ShowSliderForPoints(x + userData.coinsAllTime);
                //show rewards with additional starting gold, show achievements here
            }, userData.coins, GetRewardAnimationTime()).SetUpdate(true).SetEase(showScore).AsyncWaitForCompletion();
            
            //move progress slider to point
            await progressSlider.GetComponentInParent<CanvasGroup>().DOFade(1, 1).AsyncWaitForCompletion();
            float progressNormalized = ProgressCalculator.CalculateProgressNormalize();
            await progressSlider.DOValue(progressNormalized, progressNormalized * 2f).OnUpdate(() =>
            {
                progressPercentHandleText.text = $"{(int)(progressSlider.value * 100)}%";
            }).SetEase(Ease.Linear).AsyncWaitForCompletion();

            //show starting gold
            int addToStartingGold = userData.coins / 10;
            int startingGold = userData.startingGold;
            
            startingGoldText.text = $"Starting Gold :\\n${startingGold:N0}";
            addToStartingGoldText.text = $"+{addToStartingGold:N0}";
            
            startingGoldText.DOFade(1, 0.5f);
            await addToStartingGoldText.DOFade(1, 0.5f).AsyncWaitForCompletion();
            
            await DOTween.To(() => startingGold, x =>
            {
                startingGoldText.text = $"Starting Gold :\\n${x:N0}";
                addToStartingGoldText.text = $"+{startingGold + addToStartingGold - x:N0}";
                //show rewards with additional starting gold, show achievements here
            }, startingGold + addToStartingGold, 2f).SetEase(Ease.Linear).AsyncWaitForCompletion();
            addToStartingGoldText.text = string.Empty;
           
            //enlarge retry button
            PopScale(retryButton.transform);
            //animation compleate
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private void PopScale(Transform t)
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(t.DOScale(1.5f, 0.2f).SetEase(retryButtonEase));
        sequence.Append(t.DOScale(1f, 0.2f).SetEase(retryButtonEase));
    }

    private static float GetRewardAnimationTime()
    {
        return 3 + Mathf.Clamp((userData.coins / 300), 0, 10);
    }

    private void ShowSliderForPoints(int points)
    {
        int level = CalculateLevel(points, out int reminder);

        levelText.text = $"Level : {level}";
        ScoreLevelSliderText.text = $"{reminder}/{levelReachPoints[level]}";
        ScoreLevelSlider.value = (float)reminder / levelReachPoints[level];
    }

    private int CalculateLevel(int coins, out int reminder)
    {
        int level = 0;
        while (CanGetNextLevel(coins, level))
        {
            ConsumeForLevel(ref coins, level);
            level++;
        }

        reminder = coins;
        return level;
    }


    private void ConsumeForLevel(ref int coins, int level)
    {
        coins -= levelReachPoints[level];
    }

    private bool CanGetNextLevel(int coins, int level)
    {
        return coins >= levelReachPoints[level];
    }


    private void TryToShowHithScore(int x)
    {
        if (IsNeedToShowHithScore(x))
        {
            ShowHighScore(x);
        }
    }

    private bool IsNeedToShowHithScore(int x)
    {
        return x > userData.hightScore;
    }

    private void ShowHighScore(int value)
    {
        highScoreText.gameObject.SetActive(true);
        highScoreValue.text = $"Highs core : ${value:N0}";
    }
}