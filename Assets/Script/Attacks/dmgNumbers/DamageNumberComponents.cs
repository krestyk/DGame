using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

public struct DamageNumberEvent : IComponentData
{
    public float Damage;
    public float3 Position;
    public bool IsCritical;
}

public struct DamageNumberData
{
    public float Damage;
    public float3 Position;
    public byte IsCritical;
}

public struct DamageNumberBatchRpc : IRpcCommand
{
    public FixedList512Bytes<DamageNumberData> Numbers;
}