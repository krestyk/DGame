using System;
using UnityEngine;

public enum LobbySelectionKind
{
    Character = 0,
    BasicAttack = 1
}

[CreateAssetMenu(
    fileName = "LobbySelectionDatabase",
    menuName = "Game/Lobby Selection Database")]
public class LobbySelectionDatabase : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public int Id;
        public string DisplayName;

        [TextArea]
        public string Description;

        public Sprite Icon;
    }

    [SerializeField] private Entry[] entries;
    [SerializeField] private Sprite fallbackSprite;

    public Entry[] Entries => entries;
    public Sprite FallbackSprite => fallbackSprite;

    public bool TryGetEntry(int id, out Entry entry)
    {
        if (entries != null)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Id == id)
                {
                    entry = entries[i];
                    return true;
                }
            }
        }

        entry = default;
        return false;
    }

    public Sprite GetIcon(int id)
    {
        if (TryGetEntry(id, out Entry entry) && entry.Icon != null)
            return entry.Icon;

        return fallbackSprite;
    }

    public string GetDescription(int id)
    {
        if (TryGetEntry(id, out Entry entry))
            return entry.Description;

        return string.Empty;
    }
}