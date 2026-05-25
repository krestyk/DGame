using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct MatchPhaseChangedClientSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (rpc, entity) in
                 SystemAPI.Query<RefRO<MatchPhaseChangedRpc>>()
                     .WithAll<ReceiveRpcCommandRequest>()
                     .WithEntityAccess())
        {
            MatchPhase newPhase = rpc.ValueRO.Phase;

            if (SystemAPI.TryGetSingletonRW<MatchState>(out var matchState))
            {
                matchState.ValueRW.Phase = newPhase;

 
            }
   

            ecb.DestroyEntity(entity);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}