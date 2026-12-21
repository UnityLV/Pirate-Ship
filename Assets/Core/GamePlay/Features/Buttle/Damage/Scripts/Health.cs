using System;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


/// <summary>
/// hp component; refills to maxHealth on enable so pooled objects respawn healed
/// </summary>
public class Health : MonoBehaviour
{
    public Slider healthSlider;
    public SimpleHealthSlider simpleHealthSlizer;
    public int maxHealth = 100;
    [SerializeField] private int currentHealth;
    private int baseMaxHealth;
    private bool baseMaxHealthCaptured;
    public int CurrentHealth => currentHealth;
    public float healthNormalize => maxHealth > 0 ? Mathf.Clamp01((float)currentHealth / maxHealth) : 0f;
    public bool Alive => currentHealth > 0;
    public bool Full => currentHealth >= maxHealth;
    public event Action<int> HealthChanged;//int = delta
    public UnityEvent onTakeDamage;
    private Tween sliderTween;

    private void Awake()
    {
        CaptureBaseMaxHealth();
    }

    private void CaptureBaseMaxHealth()
    {
        if (baseMaxHealthCaptured) return;
        baseMaxHealth = maxHealth;
        baseMaxHealthCaptured = true;
    }

    private void OnEnable()
    {
        CaptureBaseMaxHealth();
        currentHealth = maxHealth;
        Notify(maxHealth, instant: true);
    }

    public void IncreaseMaxHealth(int amount, bool healDelta = true)
    {
        if (amount <= 0) return;
        CaptureBaseMaxHealth();
        maxHealth += amount;
        baseMaxHealth += amount;
        if (healDelta && currentHealth > 0)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        }
        Notify(healDelta ? amount : 0, instant: false);
    }

    public void ApplyMaxHealthMultiplier(float multiplier)
    {
        CaptureBaseMaxHealth();
        int targetMax = Mathf.Max(1, Mathf.RoundToInt(baseMaxHealth * multiplier));
        if (maxHealth != targetMax)
        {
            maxHealth = targetMax;
            currentHealth = maxHealth;
            Notify(maxHealth, instant: true);
        }
    }

    private void OnDisable()
    {
        sliderTween?.Kill();
        sliderTween = null;
    }

    public void Heal(int heal)
    {
        if (heal <= 0 || currentHealth <= 0 || Full)
        {
            return;
        }

        int actualHeal = Mathf.Min(heal, maxHealth - currentHealth);
        currentHealth += actualHeal;
        Notify(actualHeal, instant: false);
    }

    [Button]
    public virtual bool TakeDamage(int damage = 1)
    {
        if (damage <= 0 || currentHealth <= 0)
        {
            return false;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Notify(-damage, instant: false);

        if (currentHealth <= 0)
        {
            Die();
        }

        return true;
    }

    private void Notify(int delta, bool instant)
    {
        HealthChanged?.Invoke(delta);
        if (delta < 0)
        {
            onTakeDamage.Invoke();
        }
        if (ReferenceEquals(healthSlider, null) == false)
        {
            sliderTween?.Kill();
            healthSlider.maxValue = maxHealth;
            if (instant)
            {
                healthSlider.value = currentHealth;
            }
            else
            {
                sliderTween = healthSlider.DOValue(currentHealth, 0.2f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject);
            }
        }

        if (ReferenceEquals(simpleHealthSlizer, null) == false)
        {
            simpleHealthSlizer.SetHealth(healthNormalize, instant);
        }
    }

    // notifies all IDeadCallbackReceiver components on this GameObject
    protected virtual void Die()
    {
        foreach (var callback in GetComponents<IDeadCallbackReceiver>())
        {
            callback.OnDead();
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Размер и позиция гизма (например, над объектом)
        Vector3 pos = transform.position + Vector3.up * 2f;

        // Размер общей полосы здоровья
        float width = 2f;
        float height = 0.25f;

        // Доля текущего здоровья (0..1)
        float healthPercent = maxHealth > 0 ? Mathf.Clamp01((float)currentHealth / maxHealth) : 0f;

        // Левая зелёная часть - текущие жизни
        Gizmos.color = Color.green;
        Gizmos.DrawCube(pos + Vector3.left * (width * (1 - healthPercent) / 2),
            new Vector3(width * healthPercent, height, 0.1f));

        // Правая красная часть - потерянные жизни
        Gizmos.color = Color.red;
        Gizmos.DrawCube(pos + Vector3.right * (width * healthPercent / 2),
            new Vector3(width * (1 - healthPercent), height, 0.1f));
    }
}

public interface IDeadCallbackReceiver
{
    void OnDead();
}