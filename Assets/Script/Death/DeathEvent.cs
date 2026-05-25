using System.ComponentModel;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct DeathEvent : IComponentData
{
    public Entity deadEntity;
    public float3 position;
}

public struct DeathTag : IComponentData
{
}