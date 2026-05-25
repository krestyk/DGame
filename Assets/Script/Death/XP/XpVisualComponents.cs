using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

public struct MoneyVisual : IComponentData
{
    public int MoneyId;
    public int Amount;
}

public struct MoneyVisualMagnet : IComponentData
{
    public float MagnetRadius;
    public float CollectRadius;
    public float MagnetSpeed;

    public float DelayTimer;
}

public struct CollectMoneyRequest : IComponentData
{
    public int MoneyId;
}

public struct CollectMoneyBatchRpc : IRpcCommand
{
    public FixedList512Bytes<int> MoneyIds;
}