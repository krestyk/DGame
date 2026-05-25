using Unity.Entities;
using UnityEngine;

public class ContactDamageAuthoring : MonoBehaviour
{
    public float Value = 1f;
}

public class ContactDamageBaker : Baker<ContactDamageAuthoring>
{
    public override void Bake(ContactDamageAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new ContactDamage
        {
            Value = authoring.Value
        });
    }
}

public struct ContactDamage : IComponentData
{
    public float Value;
}