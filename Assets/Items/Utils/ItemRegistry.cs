using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemRegistry", menuName = "ScriptableObjects/Item Registry", order = 1)]
public class ItemRegistry : ScriptableObject {
    public List<InterfaceReference<ISpawnableGroup>> items;
    public List<InterfaceReference<ISpawnableGroup>> letters;
    public List<InterfaceReference<ISpawnableGroup>> puzzles;

    public IEnumerable<ISpawnableGroup> GetGroupsFor(IDifficulty difficulty) {
        var list = difficulty.Variant switch {
            Variant.Items => items,
            Variant.Letters => letters,
            Variant.Puzzles => puzzles,
            var _ => throw new NotImplementedException()
        };
        return list
            // Hide placeholders in release build
            .Where(i => Debug.isDebugBuild || !i.Value.IsPlaceholder)
            .Where(i => i.Value.Difficulty == difficulty.Difficulty)
            .Select(i => i.Value);
    }
}