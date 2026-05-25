using Unity.Entities;
using Unity.NetCode;

public struct MoneyDrop : IComponentData
{
    public int MoneyId;
    public int Amount;
}

public struct MoneyDropIdCounter : IComponentData
{
    public int NextId;
}

public struct DropMoneyOnDeath : IComponentData
{
    public int CoinCount;
    public int MoneyPerCoin;
}

public struct PlayerWallet : IComponentData
{
    [GhostField] public int Money;
}