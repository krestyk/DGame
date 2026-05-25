using TMPro;
using Unity.Entities;
using UnityEngine;

public class EnemyCounterMono : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float updateTime = 0.5f;

    private float timer;

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer > 0f)
            return;

        timer = updateTime;

        World serverWorld = GetWorld("ServerWorld");

        if (serverWorld == null)
        {
            if (text != null)
                text.text = "ServerWorld: not found";

            return;
        }

        int enemyCount = CountEnemies(serverWorld);
        int allEntities = serverWorld.EntityManager.UniversalQuery.CalculateEntityCount();

        if (text != null)
        {
            text.text =
                "Enemies: " + enemyCount + "\n" +
                "Server entities: " + allEntities;
        }
    }

    private World GetWorld(string worldName)
    {
        foreach (World world in World.All)
        {
            if (world != null && world.IsCreated && world.Name == worldName)
                return world;
        }

        return null;
    }

    private int CountEnemies(World world)
    {
        EntityQuery query = world.EntityManager.CreateEntityQuery(
            ComponentType.ReadOnly<EnemyTag>());

        int count = query.CalculateEntityCount();

        query.Dispose();

        return count;
    }
}