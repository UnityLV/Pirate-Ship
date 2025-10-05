using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

//есть система спавна золотых ящиков,
//ящик это объект который стоит на карте не движимо,
//его можно стрелять, он может быть убит и при смерти выпадут хорошие награды

//рандомно если ещё ни 1 ящика не существуеткаждую секунду 10% шанс заспавнится ящику,
//каждый раз как ящик неудаётся заспавнить по шансы шанс увеличиваеться на 5%

//после появления если мы его не видим на него в интерфейсе указывает направленная на него стрелочка
//

public class GoldChestSpawnSystem : MonoBehaviour
{
    public GoldChest prefab;
    private float startDelay = 0;
    private float repeatRate = 1;

    private float currentChance = 0;

    public void StartSpawning()
    {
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

        float value = Random.value;
        if (value > currentChance)
        {
            currentChance += 0.01f;
            return;
        }

        currentChance = 0;
        Spawn();
    }

    private void Spawn()
    {
        Instantiate(prefab, nextFarSpawnPoint(), Quaternion.identity);
    }
}