using Unity.Entities;
using UnityEngine;


public struct LobbyAvatarTag : IComponentData { }
public class LobbyPlayerTagAuthoring : MonoBehaviour
{
    private class Baker : Baker<LobbyPlayerTagAuthoring>
    {
        public override void Bake(LobbyPlayerTagAuthoring authoring)
        {
            AddComponent<LobbyAvatarTag>(GetEntity(TransformUsageFlags.Dynamic));
        }
    }
}