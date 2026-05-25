using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;


[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
public partial struct HoverSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PhysicsWorldSingleton>();
        state.RequireForUpdate<Hover>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var world = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
        float deltaTime = SystemAPI.Time.DeltaTime;

        var localToWorldLookup = SystemAPI.GetComponentLookup<LocalToWorld>(true);

        new HoverJob
        {
            World = world,
            DeltaTime = deltaTime,
            LocalToWorldLookup = localToWorldLookup
        }.Schedule();
    }

    [BurstCompile]
    public partial struct HoverJob : IJobEntity
    {
        [ReadOnly] public PhysicsWorldSingleton World;
        [ReadOnly] public ComponentLookup<LocalToWorld> LocalToWorldLookup;

        public float DeltaTime;

        private void Execute(ref PhysicsVelocity velocity, in Hover hover)
        {
            if (!LocalToWorldLookup.HasComponent(hover.RayPointEntity))
                return;

            LocalToWorld rayPointLtw = LocalToWorldLookup[hover.RayPointEntity];

            float3 start = rayPointLtw.Position;
            float3 down = -rayPointLtw.Up;
            float3 end = start + down * hover.RayLength;

            RaycastInput input = new RaycastInput
            {
                Start = start,
                End = end,
                Filter = CollisionFilter.Default
            };

            if (!World.CastRay(input, out RaycastHit hit))
                return;

            float distance = hover.RayLength * hit.Fraction;

            float rayDirVel = math.dot(down, velocity.Linear);
            float x = distance - hover.TargetHeight;

            float springForce =
                (x * hover.SpringStrength) -
                (rayDirVel * hover.Damping);

            velocity.Linear += down * springForce * DeltaTime;
        }
    }
}