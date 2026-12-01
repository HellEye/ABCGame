using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Category", menuName = "Items/Category", order = 3)]
public class ItemCategorySO : ScriptableObject, ISpawnableGroup {
    [SerializeField] string groupName;

    [SerializeField] [Tooltip("Text to display as a hint")]
    string targetText;

    public List<ItemSO> items;
    [SerializeField] Difficulty difficulty;

    [InfoBanner("This group doesn't have enough items that are not placeholders")]

    public bool IsPlaceholder => items.Count(item => !item.IsPlaceholder) <= 3;

    public Type type => typeof(ItemCategorySO);
    public Difficulty Difficulty => difficulty;
    public string Title => groupName;
    public string TargetText => targetText;

    public (IEnumerable<IElement> targets, IEnumerable<IElement> allItems) PickItems(IDifficulty difficulty,
        MainMenuSettingsData data, ExcludeItemsSO excludedItems) {
        if (difficulty.Variant == Variant.Puzzles) return (Enumerable.Empty<IElement>(), Enumerable.Empty<IElement>());
        var excludedList = excludedItems.ExcludeFrom(items, data).ToList();
        var pickedItems = excludedList.Where(item => Debug.isDebugBuild || !item.IsPlaceholder)
            .PickRandom(difficulty.ItemTypes);
        var targets = pickedItems.PickRandom(difficulty.TargetTypes);
        return (targets, pickedItems);
    }
}