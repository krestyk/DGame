using Unity.Entities;
using UnityEngine;

public class LocalPlayerTagAuthoring : MonoBehaviour
{
}
public class LocalPlayerTagBaker : Baker<LocalPlayerTagAuthoring>
{
    public override void Bake(LocalPlayerTagAuthoring obj)
    {
        var entity = GetEntity(TransformUsageFlags.None);
        AddComponent<LocalPlayerTag>(entity);
    }
}

public struct LocalPlayerTag : IComponentData
{

}