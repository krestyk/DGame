using Unity.Entities;
using UnityEngine;

public struct GameplayPlayerTag : IComponentData { }
public class GameplayPlayerTagAuthoring : MonoBehaviour
{
    private class Baker : Baker<GameplayPlayerTagAuthoring>
    {
        public override void Bake(GameplayPlayerTagAuthoring authoring)
        {
            AddComponent<GameplayPlayerTag>(GetEntity(TransformUsageFlags.Dynamic));
        }
    }
}