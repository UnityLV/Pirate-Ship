using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;


/// <summary>
/// end-of-run summary sequence (score, achievements, boss progress, starting gold); tap/key skips to final state
/// </summary>
public class DeadScreen : MonoBehaviour
{
    public struct RunResultSnapshot
    {
        public int runCoins;
        public int previousCoinsAllTime;
        public int previousHighScore;
        public int previousStartingGold;
    }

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

    // Tuned so Level 4 (Navigator) caps at 3000 (matching Frantic Frigates reference screenshot)
    private static int[] levelReachPoints = new[] { 100, 250, 500, 1000, 3000, 6000, 10000, 16000, 999999 };
    private static readonly string[] levelRankTitles = new[]
    {
        "Cabin Boy",
        "Deckhand",
        "Boatswain",
        "Helmsman",
        "Navigator",
        "First Mate",
        "Captain",
        "Commodore",
        "Admiral"
    };
    private CancellationTokenSource animCts;
    private RunResultSnapshot? pendingSnapshot;
    private RunResultSnapshot activeSnapshot;
    private bool isAnimating;
    private bool skipRequested;
    private float enabledAtUnscaledTime;

    // snapshots values before saving so animation counts up from the previous records
    public void SetRunResult(RunResultSnapshot snapshot)
    {
        pendingSnapshot = snapshot;
    }

    private void OnEnable()
    {
        activeSnapshot = pendingSnapshot ?? new RunResultSnapshot
        {
            runCoins = userData != null ? Mathf.Max(0, userData.coins) : 0,
            previousCoinsAllTime = UserData.coinsAllTime,
            previousHighScore = UserData.hightScore,
            previousStartingGold = UserData.startingGold
        };
        pendingSnapshot = null;

        skipRequested = false;
        isAnimating = true;
        enabledAtUnscaledTime = Time.unscaledTime;

        CancelAnimation();
        animCts = new CancellationTokenSource();
        StartAnimation(animCts.Token).Forget();
    }

    private void Update()
    {
        if (!isAnimating || skipRequested)
        {
            return;
        }

        // short grace period so the tap that ended the run doesn't skip immediately
        if (Time.unscaledTime - enabledAtUnscaledTime < 0.2f)
        {
            return;
        }

        bool keySkip = Keyboard.current != null &&
                       (Keyboard.current.spaceKey.wasPressedThisFrame ||
                        Keyboard.current.enterKey.wasPressedThisFrame ||
                        Keyboard.current.escapeKey.wasPressedThisFrame);

        bool pointerSkip = Pointer.current != null &&
                           Pointer.current.press.wasPressedThisFrame &&
                           (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());

        if (keySkip || pointerSkip)
        {
            skipRequested = true;
            CancelAnimation();
            ApplyFinalState();
        }
    }

    private void OnDisable()
    {
        isAnimating = false;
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
        if (highScoreText != null) highScoreText.SetActive(false);
        if (highScoreValue != null) highScoreValue.text = string.Empty;
        if (progressPercentHandleText != null) progressPercentHandleText.text = "0%";
        if (startingGoldText != null)
        {
            startingGoldText.text = string.Empty;
            startingGoldText.alpha = 0;
        }
        if (addToStartingGoldText != null)
        {
            addToStartingGoldText.text = string.Empty;
            addToStartingGoldText.alpha = 0;
        }
        if (newAchievementScreen != null) newAchievementScreen.SetActive(false);

        var progressGroup = progressSlider != null ? progressSlider.GetComponentInParent<CanvasGroup>() : null;
        if (progressGroup != null) progressGroup.alpha = 0;

        try
        {
            await CountPoints(token);
            await ShowAchievements(token);
            await MoveProgressSlider(token);
            await AddStartingGold(token);
            PopScale(retryButton != null ? retryButton.transform : null);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            isAnimating = false;
        }
    }

    private void ApplyFinalState()
    {
        isAnimating = false;

        int runCoins = activeSnapshot.runCoins;
        if (pointsText != null)
        {
            pointsText.text = $"Score: ${runCoins:N0}";
        }

        TryToShowHithScore(runCoins);
        ShowSliderForPoints(runCoins + activeSnapshot.previousCoinsAllTime);

        if (newAchievementScreen != null)
        {
            newAchievementScreen.transform.DOKill();
            newAchievementScreen.SetActive(false);
        }
        if (newAchievementRewardGoldText != null)
        {
            newAchievementRewardGoldText.transform.DOKill();
        }

        if (progressSlider != null)
        {
            progressSlider.DOKill();
            var progressGroup = progressSlider.GetComponentInParent<CanvasGroup>();
            if (progressGroup != null)
            {
                progressGroup.DOKill();
                progressGroup.alpha = 1f;
            }

            float progressNormalized = ProgressCalculator.CalculateProgressNormalize();
            progressSlider.value = progressNormalized;
            if (progressPercentHandleText != null)
            {
                progressPercentHandleText.text = $"{(int)(progressNormalized * 100)}%";
            }
        }

        CalculateStartingGoldBreakdown(out int baseStartingGold, out int addToStartingGold);
        if (startingGoldText != null)
        {
            startingGoldText.DOKill();
            startingGoldText.alpha = 1f;
            startingGoldText.text = $"Starting Gold:\n${baseStartingGold + addToStartingGold:N0}";
        }
        if (addToStartingGoldText != null)
        {
            addToStartingGoldText.DOKill();
            addToStartingGoldText.alpha = 0f;
            addToStartingGoldText.text = string.Empty;
        }

        PopScale(retryButton != null ? retryButton.transform : null);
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

    // subtracts unlocked achievement bonuses already baked into previousStartingGold so they aren't shown twice
    private void CalculateStartingGoldBreakdown(out int baseStartingGold, out int addToStartingGold)
    {
        int achievementBonus = newAchievementsTracker != null
            ? newAchievementsTracker.newInThisRun.Sum(a => a != null ? a.rewardStartCoins : 0)
            : 0;
        int unlockedAchievementBonus = newAchievementsTracker != null
            ? newAchievementsTracker.newInThisRun.Where(a => a != null && a.State.unlocked).Sum(a => a.rewardStartCoins)
            : 0;
        int runBonus = activeSnapshot.runCoins / 10;
        addToStartingGold = runBonus + achievementBonus;
        baseStartingGold = Mathf.Max(0, activeSnapshot.previousStartingGold - unlockedAchievementBonus);
    }

    private async UniTask AddStartingGold(CancellationToken token)
    {
        if (startingGoldText == null || addToStartingGoldText == null) return;

        CalculateStartingGoldBreakdown(out int startingGold, out int addToStartingGold);

        startingGoldText.text = $"Starting Gold:\n${startingGold:N0}";
        addToStartingGoldText.text = $"+{addToStartingGold:N0}";

        startingGoldText.DOFade(1, 0.4f).SetUpdate(true).SetLink(gameObject);
        await WaitTweenAsync(addToStartingGoldText.DOFade(1, 0.4f).SetUpdate(true).SetLink(gameObject), token);

        await WaitTweenAsync(DOTween.To(() => startingGold, x =>
        {
            if (startingGoldText == null || addToStartingGoldText == null) return;
            startingGoldText.text = $"Starting Gold:\n${x:N0}";
            addToStartingGoldText.text = $"+{startingGold + addToStartingGold - x:N0}";
        }, startingGold + addToStartingGold, 1.2f)
            .SetUpdate(true)
            .SetEase(Ease.Linear)
            .SetLink(gameObject), token);

        addToStartingGoldText.text = string.Empty;
    }

    private async UniTask MoveProgressSlider(CancellationToken token)
    {
        if (progressSlider == null) return;

        var progressGroup = progressSlider.GetComponentInParent<CanvasGroup>();
        if (progressGroup != null)
        {
            await WaitTweenAsync(progressGroup.DOFade(1, 0.5f).SetUpdate(true).SetLink(gameObject), token);
        }

        float progressNormalized = ProgressCalculator.CalculateProgressNormalize();
        await WaitTweenAsync(progressSlider.DOValue(progressNormalized, Mathf.Max(0.1f, progressNormalized * 1.2f))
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
        int runCoins = activeSnapshot.runCoins;
        await WaitTweenAsync(DOTween.To(() => 0, x =>
        {
            if (pointsText != null)
            {
                pointsText.text = $"Score: ${x:N0}";
            }
            TryToShowHithScore(x);
            ShowSliderForPoints(x + activeSnapshot.previousCoinsAllTime);
        }, runCoins, GetRewardAnimationTime(runCoins))
            .SetUpdate(true)
            .SetEase(showScore)
            .SetLink(gameObject), token);
    }

    private async UniTask ShowAchievements(CancellationToken token)
    {
        if (newAchievementsTracker == null || newAchievementScreen == null) return;
        foreach (var a in newAchievementsTracker.newInThisRun)
        {
            if (a == null) continue;
            await UniTask.WaitForSeconds(0.2f, ignoreTimeScale: true, cancellationToken: token);
            if (newAchievementText != null) newAchievementText.text = $"{a.Title}\n\n{a.Description}";
            if (newAchievementRewardGoldText != null) newAchievementRewardGoldText.text = $"+{a.rewardStartCoins}$ Starting Gold";
            newAchievementScreen.SetActive(true);
            newAchievementScreen.transform.localScale = Vector3.one * 1.4f;
            newAchievementScreen.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, -20f));

            newAchievementScreen.transform.DORotate(Vector3.zero, 0.2f).SetUpdate(true).SetLink(gameObject);
            await WaitTweenAsync(newAchievementScreen.transform.DOScale(Vector3.one, 0.45f)
                .SetUpdate(true)
                .SetEase(Ease.InBack)
                .SetLink(gameObject), token);
            if (newAchievementRewardGoldText != null)
            {
                newAchievementRewardGoldText.transform.DOPunchScale(Vector3.one * 0.3f, 0.8f, 0, 0)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }
            await UniTask.WaitForSeconds(2f, ignoreTimeScale: true, cancellationToken: token);
            newAchievementScreen.SetActive(false);
        }
    }

    private void PopScale(Transform t)
    {
        if (t == null) return;
        t.DOKill();
        t.localScale = Vector3.one;
        Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Append(t.DOScale(1.35f, 0.18f).SetEase(retryButtonEase));
        sequence.Append(t.DOScale(1f, 0.18f).SetEase(retryButtonEase));
    }

    private static float GetRewardAnimationTime(int runCoins)
    {
        return Mathf.Clamp(1.5f + (runCoins / 600f), 1.5f, 4f);
    }

    private void ShowSliderForPoints(int points)
    {
        int level = CalculateLevel(points, out int reminder);
        int cap = levelReachPoints[Mathf.Min(level, levelReachPoints.Length - 1)];

        string rank = levelRankTitles[Mathf.Clamp(level, 0, levelRankTitles.Length - 1)];
        if (levelText != null) levelText.text = $"Level {level}\n{rank}";
        if (ScoreLevelSliderText != null) ScoreLevelSliderText.text = $"{reminder}/{cap}";
        if (ScoreLevelSlider != null) ScoreLevelSlider.value = cap > 0 ? Mathf.Clamp01((float)reminder / cap) : 1f;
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
        return x > activeSnapshot.previousHighScore;
    }

    private void ShowHighScore(int value)
    {
        if (highScoreText != null) highScoreText.SetActive(true);
        if (highScoreValue != null) highScoreValue.text = $"High Score: ${value:N0}";
    }
}