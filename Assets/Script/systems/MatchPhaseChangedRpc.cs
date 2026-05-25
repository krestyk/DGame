using Unity.NetCode;

public struct MatchPhaseChangedRpc : IRpcCommand
{
    public MatchPhase Phase;
}