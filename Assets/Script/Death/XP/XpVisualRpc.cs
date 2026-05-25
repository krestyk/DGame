using Unity.Collections;
using Unity.Mathematics;
using Unity.NetCode;

public struct MoneyVisualSpawnData
{
    public int MoneyId;
    public int Amount;
    public float3 Position;
    public uint Seed;
}

public struct SpawnMoneyVisualBatchRpc : IRpcCommand
{
    public FixedList512Bytes<MoneyVisualSpawnData> Drops;
}