using UnityEngine;

//есть система спавна золотых ящиков,
//ящик это объект который стоит на карте не движимо,
//его можно стрелять, он может быть убит и при смерти выпадут хорошие награды

//рандомно если ещё ни 1 ящика не существуеткаждую секунду 10% шанс заспавнится ящику,
//каждый раз как ящик неудаётся заспавнить по шансы шанс увеличиваеться на 5%

//после появления если мы его не видим на него в интерфейсе указывает направленная на него стрелочка
//

/// <summary>
/// checks every second when no chest or boss is active; starts at 10% and grows +5% per miss
/// </summary>
public class GoldChestSpawnSystem : MonoBehaviour
{
    public GoldChest prefab;
    private float startDelay = 0;
    private float repeatRate = 1;

    private const float BaseChance = 0.10f;
    private const float ChanceStep = 0.05f;
    private float currentChance = BaseChance;

    public void StartSpawning()
    {
        currentChance = BaseChance;
        CancelInvoke(nameof(AttemptToSpawn));
        InvokeRepeating(nameof(AttemptToSpawn), startDelay, repeatRate);
    }

    public void StopSpawning()
    {
        CancelInvoke(nameof(AttemptToSpawn));
    }

    private void AttemptToSpawn()
    {
        if (GoldChest.Current != null || Boss.Current != null) //chest exist or boss
        {
            return;
        }

        if (Random.value >= currentChance)
        {
            currentChance = Mathf.Min(1f, currentChance + ChanceStep);
            return;
        }

        currentChance = BaseChance;
        Spawn();
    }

    private void Spawn()
    {
        Instantiate(prefab, nextFarSpawnPoint(), Quaternion.identity);
    }
}