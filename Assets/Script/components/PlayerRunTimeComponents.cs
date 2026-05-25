using Unity.Entities;

public struct OwnedByPlayer : IComponentData
{
    public int NetworkId;
}
public struct DestroyWithOwner : IComponentData
{
}
public struct ConnectionCleanupHandled : IComponentData
{
}