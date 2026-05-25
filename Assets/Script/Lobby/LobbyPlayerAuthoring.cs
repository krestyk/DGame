using Unity.Collections;
using Unity.Entities;
using UnityEngine;

public struct LobbyPlayerPrefabTag : IComponentData { }

public class LobbyPlayerAuthoring : MonoBehaviour
{
    public bool ready = false;
    public int characterId = -1;
    public int basicAttackId = -1;

    public int passiveAbility1 = -1;
    public int passiveAbility2 = -1;
    public int activeAbility1 = -1;
    public int activeAbility2 = -1;

    private class Baker : Baker<LobbyPlayerAuthoring>
    {
        public override void Bake(LobbyPlayerAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent<LobbyPlayerPrefabTag>(entity);

            AddComponent(entity, new LobbyPlayer
            {
                OwnerNetworkId = -1,
                Ready = authoring.ready,
                CharacterId = authoring.characterId
            });

            var passiveIds = new FixedList32Bytes<int>();
            if (authoring.passiveAbility1 >= 0) passiveIds.Add(authoring.passiveAbility1);
            if (authoring.passiveAbility2 >= 0) passiveIds.Add(authoring.passiveAbility2);

            var activeIds = new FixedList32Bytes<int>();
            if (authoring.activeAbility1 >= 0) activeIds.Add(authoring.activeAbility1);
            if (authoring.activeAbility2 >= 0) activeIds.Add(authoring.activeAbility2);

            AddComponent(entity, new LobbyPlayerLoadout
            {
                BasicAttackId = authoring.basicAttackId,
              //  PassiveAbilityIds = passiveIds,
              //  ActiveAbilityIds = activeIds
            });
        }
    }
}