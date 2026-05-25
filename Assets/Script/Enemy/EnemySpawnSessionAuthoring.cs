using System;
using Unity.Entities;
using UnityEngine;

public class EnemySpawnSessionConfigAuthoring : MonoBehaviour
{
    [Serializable]
    public class EnemySpawnSessionData
    {
        public int SessionId = 1;
        public GameObject EnemyPrefab;

        public float StartTime = 0f;
        public float EndTime = 600f;

        public float SpawnInterval = 3f;
        public int SpawnCount = 3;
        public int MaxAlive = 30;

        public float HealthMultiplier = 1f;
    }

    public EnemySpawnSessionData[] Sessions;
}

public class EnemySpawnSessionConfigBaker : Baker<EnemySpawnSessionConfigAuthoring>
{
    public override void Bake(EnemySpawnSessionConfigAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        AddComponent<EnemySpawnSessionConfig>(entity);

        AddComponent(entity, new MatchSpawnTimer
        {
            Time = 0f
        });

        DynamicBuffer<EnemySpawnSessionElement> buffer =
            AddBuffer<EnemySpawnSessionElement>(entity);

        if (authoring.Sessions == null)
            return;

        for (int i = 0; i < authoring.Sessions.Length; i++)
        {
            EnemySpawnSessionConfigAuthoring.EnemySpawnSessionData session = authoring.Sessions[i];

            if (session.EnemyPrefab == null)
                continue;

            buffer.Add(new EnemySpawnSessionElement
            {
                SessionId = session.SessionId,
                EnemyPrefab = GetEntity(session.EnemyPrefab, TransformUsageFlags.Dynamic),

                StartTime = session.StartTime,
                EndTime = session.EndTime,

                SpawnInterval = session.SpawnInterval,
                Timer = 0f,

                SpawnCount = session.SpawnCount,
                MaxAlive = session.MaxAlive,

                HealthMultiplier = session.HealthMultiplier
            });
        }
    }
}