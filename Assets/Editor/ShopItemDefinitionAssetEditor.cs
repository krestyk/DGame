using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ShopItemDefinitionAsset))]
public class ShopItemDefinitionAssetEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawPropertiesExcluding(serializedObject, "Effects");

        ShopItemDefinitionAsset item = (ShopItemDefinitionAsset)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Effects", EditorStyles.boldLabel);

        if (item.Effects == null)
            item.Effects = new System.Collections.Generic.List<ShopItemEffectData>();

        for (int i = 0; i < item.Effects.Count; i++)
        {
            ShopItemEffectData effect = item.Effects[i];

            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.BeginHorizontal();

            string effectName = effect == null ? "Empty Effect" : effect.GetType().Name;
            EditorGUILayout.LabelField($"Element {i}: {effectName}", EditorStyles.boldLabel);

            if (GUILayout.Button("Remove", GUILayout.Width(80)))
            {
                Undo.RecordObject(item, "Remove Shop Effect");
                item.Effects.RemoveAt(i);
                EditorUtility.SetDirty(item);
                break;
            }

            EditorGUILayout.EndHorizontal();

            if (effect is DamageBonusEffectData damage)
            {
                damage.Flat = EditorGUILayout.FloatField("Flat", damage.Flat);
                damage.Percent = EditorGUILayout.FloatField("Percent", damage.Percent);
            }
            else if (effect is ProjectileSpeedBonusEffectData speed)
            {
                speed.Flat = EditorGUILayout.FloatField("Flat", speed.Flat);
                speed.Percent = EditorGUILayout.FloatField("Percent", speed.Percent);
            }
            else if (effect is LifetimeBonusEffectData lifetime)
            {
                lifetime.Flat = EditorGUILayout.FloatField("Flat", lifetime.Flat);
                lifetime.Percent = EditorGUILayout.FloatField("Percent", lifetime.Percent);
            }
            else if (effect is RadiusBonusEffectData radius)
            {
                radius.Flat = EditorGUILayout.FloatField("Flat", radius.Flat);
                radius.Percent = EditorGUILayout.FloatField("Percent", radius.Percent);
            }
            else if (effect is HomingProjectilesEffectData homing)
            {
                homing.TurnSpeed = EditorGUILayout.FloatField("Turn Speed", homing.TurnSpeed);
                homing.SearchRadius = EditorGUILayout.FloatField("Search Radius", homing.SearchRadius);
            }
            else if (effect is SpawnPuddleOnHitEffectData puddle)
            {
                puddle.Chance = EditorGUILayout.FloatField("Chance", puddle.Chance);
                puddle.DamagePerTick = EditorGUILayout.FloatField("Damage Per Tick", puddle.DamagePerTick);
                puddle.Radius = EditorGUILayout.FloatField("Radius", puddle.Radius);
                puddle.TickInterval = EditorGUILayout.FloatField("Tick Interval", puddle.TickInterval);
                puddle.Lifetime = EditorGUILayout.FloatField("Lifetime", puddle.Lifetime);
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(5);

        if (GUILayout.Button("Add Damage Bonus"))
            AddEffect(item, new DamageBonusEffectData());

        if (GUILayout.Button("Add Projectile Speed Bonus"))
            AddEffect(item, new ProjectileSpeedBonusEffectData());

        if (GUILayout.Button("Add Lifetime Bonus"))
            AddEffect(item, new LifetimeBonusEffectData());

        if (GUILayout.Button("Add Radius Bonus"))
            AddEffect(item, new RadiusBonusEffectData());

        if (GUILayout.Button("Add Homing Projectiles"))
            AddEffect(item, new HomingProjectilesEffectData());

        if (GUILayout.Button("Add Spawn Puddle On Hit"))
            AddEffect(item, new SpawnPuddleOnHitEffectData());

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed)
            EditorUtility.SetDirty(item);
    }

    private static void AddEffect(ShopItemDefinitionAsset item, ShopItemEffectData effect)
    {
        Undo.RecordObject(item, "Add Shop Effect");

        item.Effects.Add(effect);

        EditorUtility.SetDirty(item);
        AssetDatabase.SaveAssets();
    }
}