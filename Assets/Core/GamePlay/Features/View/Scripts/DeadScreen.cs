using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DeadScreen : MonoBehaviour
{
    public GameObject newAchievementScreen;
    public TMP_Text newAchievementText;
    public TMP_Text newAchievementRewardGoldText;
    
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
    private CancellationTokenSource animCts;

    private void OnEnable()
    {
        CancelAnimation();
        animCts = new CancellationTokenSource();
        StartAnimation(animCts.Token).Forget();
    }

    private void OnDisable()
    {
        CancelAnimation();
    }

    private void CancelAnimation()
    {
        if (animCts == null) return;
        animCts.Cancel();
        animCts.Dispose();
        animCts = null;
    }

    private async UniTaskVoid StartAnimation(CancellationToken token)
    {
        highScoreText.SetActive(false);
        highScoreValue.text = string.Empty;
        progressPercentHandleText.text = "0%";
        startingGoldText.text = string.Empty;
        addToStartingGoldText.text = string.Empty;
        startingGoldText.alpha = 0;
        addToStartingGoldText.alpha = 0;
        
        var progressGroup = progressSlider.GetComponentInParent<CanvasGroup>();
        if (progressGroup != null) progressGroup.alpha = 0;

        try
        {
            await CountPoints(token);
            await ShowAchievements(token);
            await MoveProgressSlider(token);
            await AddStartingGold(token);
            PopScale(retryButton.transform);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private static async UniTask WaitTweenAsync(Tween tween, CancellationToken token)
    {
        if (tween == null) return;
        using (token.Register(() =>
               {
                   if (tween.IsActive()) tween.Kill();
               }))
        {
            await tween.AsyncWaitForCompletion();
        }
        token.ThrowIfCancellationRequested();
    }

    private async UniTask AddStartingGold(CancellationToken token)
    {
        int achievementBonus = newAchievementsTracker != null
            ? newAchievementsTracker.newInThisRun.Sum(a => a != null ? a.rewardStartCoins : 0)
            : 0;
        int unlockedAchievementBonus = newAchievementsTracker != null
            ? newAchievementsTracker.newInThisRun.Where(a => a != null && a.State.unlocked).Sum(a => a.rewardStartCoins)
            : 0;
        int runBonus = userData.coins / 10;
        int addToStartingGold = runBonus + achievementBonus;
        // UserData.startingGold already includes unlocked achievements (not mock locked items in Editor).
        int startingGold = Mathf.Max(0, UserData.startingGold - unlockedAchievementBonus);

        startingGoldText.text = $"Starting Gold :\n${startingGold:N0}";
        addToStartingGoldText.text = $"+{addToStartingGold:N0}";

        startingGoldText.DOFade(1, 0.5f).SetUpdate(true).SetLink(gameObject);
        await WaitTweenAsync(addToStartingGoldText.DOFade(1, 0.5f).SetUpdate(true).SetLink(gameObject), token);

        await WaitTweenAsync(DOTween.To(() => startingGold, x =>
        {
            if (startingGoldText == null || addToStartingGoldText == null) return;
            startingGoldText.text = $"Starting Gold :\n${x:N0}";
            addToStartingGoldText.text = $"+{startingGold + addToStartingGold - x:N0}";
        }, startingGold + addToStartingGold, 2f)
            .SetUpdate(true)
            .SetEase(Ease.Linear)
            .SetLink(gameObject), token);

        addToStartingGoldText.text = string.Empty;
    }

    private async UniTask MoveProgressSlider(CancellationToken token)
    {
        var progressGroup = progressSlider.GetComponentInParent<CanvasGroup>();
        if (progressGroup != null)
        {
            await WaitTweenAsync(progressGroup.DOFade(1, 1).SetUpdate(true).SetLink(gameObject), token);
        }

        float progressNormalized = ProgressCalculator.CalculateProgressNormalize();
        await WaitTweenAsync(progressSlider.DOValue(progressNormalized, Mathf.Max(0.01f, progressNormalized * 2f))
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                if (progressPercentHandleText != null)
                    progressPercentHandleText.text = $"{(int)(progressSlider.value * 100)}%";
            })
            .SetEase(Ease.Linear), token);
    }

    private async UniTask CountPoints(CancellationToken token)
    {
        await WaitTweenAsync(DOTween.To(() => 0, x =>
        {
            if (pointsText == null) return;
            pointsText.text = $"Score : ${x:N0}";
            TryToShowHithScore(x);
            ShowSliderForPoints(x + UserData.coinsAllTime);
        }, userData.coins, GetRewardAnimationTime())
            .SetUpdate(true)
            .SetEase(showScore)
            .SetLink(gameObject), token);
    }

    private async UniTask ShowAchievements(CancellationToken token)
    {
        if (newAchievementsTracker == null) return;
        foreach (var a in newAchievementsTracker.newInThisRun)
        {
            await UniTask.WaitForSeconds(0.2f, ignoreTimeScale: true, cancellationToken: token);
            newAchievementText.text = $"{a.Title}\n\n{a.Description}";
            newAchievementRewardGoldText.text = $"+{a.rewardStartCoins}$ Starting Gold";
            newAchievementScreen.SetActive(true);
            newAchievementScreen.transform.localScale = Vector3.one * 1.4f;
            newAchievementScreen.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, -20f));

            newAchievementScreen.transform.DORotate(Vector3.zero, 0.2f).SetUpdate(true).SetLink(gameObject);
            await WaitTweenAsync(newAchievementScreen.transform.DOScale(Vector3.one, 0.5f)
                .SetUpdate(true)
                .SetEase(Ease.InBack)
                .SetLink(gameObject), token);
            newAchievementRewardGoldText.transform.DOPunchScale(Vector3.one * 0.3f, 1, 0, 0)
                .SetUpdate(true)
                .SetLink(gameObject);
            await UniTask.WaitForSeconds(3f, ignoreTimeScale: true, cancellationToken: token);
            newAchievementScreen.SetActive(false);
        }
    }

    private void PopScale(Transform t)
    {
        if (t == null) return;
        Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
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
        int cap = levelReachPoints[Mathf.Min(level, levelReachPoints.Length - 1)];

        levelText.text = $"Level : {level}";
        ScoreLevelSliderText.text = $"{reminder}/{cap}";
        ScoreLevelSlider.value = cap > 0 ? Mathf.Clamp01((float)reminder / cap) : 1f;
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
        return level < levelReachPoints.Length - 1 && coins >= levelReachPoints[level];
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
        return x > UserData.hightScore;
    }

    private void ShowHighScore(int value)
    {
        highScoreText.SetActive(true);
        highScoreValue.text = $"High Score : ${value:N0}";
    }
}