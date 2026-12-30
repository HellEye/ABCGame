using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemGroup", menuName = "Items/Group", order = 2)]
public class ItemGroup : ScriptableObject, ISpawnableGroup {
    [SerializeField] string groupName;

    [SerializeField] [Tooltip("Text to display as a hint")]
    string targetText;

    public List<ItemSO> items;

    [SerializeField] Difficulty difficulty;

    [InfoBanner("This group doesn't have enough items that are not placeholders")]

    public bool IsPlaceholder => items.Count(item => !item.IsPlaceholder) <= 3;

    public Type type => typeof(ItemGroup);
    public Difficulty Difficulty => difficulty;
    public string Title => groupName;
    public string TargetText => targetText;

    public (IEnumerable<IElement> targets, IEnumerable<IElement> allItems) PickItems(IDifficulty difficulty,
        MainMenuSettingsData settings, ExcludeItemsSO excludeItems) {
        if (difficulty.Variant == Variant.Puzzles) return (Enumerable.Empty<IElement>(), Enumerable.Empty<IElement>());
        var excludedItems = excludeItems.ExcludeFrom(items, settings).ToList();
        var pickedItems = excludedItems.Where(i => Debug.isDebugBuild || !i.IsPlaceholder)
            .PickRandom(difficulty.ItemTypes);
        var targets = pickedItems.PickRandom(difficulty.TargetTypes);
        return (targets, pickedItems);
    }
}