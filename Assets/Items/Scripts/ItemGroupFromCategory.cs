using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

[CreateAssetMenu(fileName = "Category", menuName = "Items/Group from category", order = 3)]
public class ItemGroupFromCategory : ScriptableObject, ISpawnableGroup {
    [SerializeField] string groupName;

    [SerializeField] [Tooltip("Text to display as a hint")]
    string targetText;

    public List<ItemSO> targets;
    public List<ItemCategorySO> categories;
    [SerializeField] Difficulty difficulty;

    [InfoBanner("This group doesn't have enough items that are not placeholders")]

    public bool IsPlaceholder =>
        categories.SelectMany(c => c.items).Count(i => !i.IsPlaceholder) < 3 ||
        targets.All(item => item.IsPlaceholder);

    public Type type => typeof(ItemGroupFromCategory);
    public Difficulty Difficulty => difficulty;
    public string Title => groupName;
    public string TargetText => targetText;

    public (IEnumerable<IElement> targets, IEnumerable<IElement> allItems) PickItems(IDifficulty difficulty,
        MainMenuSettingsData data, ExcludeItemsSO excludedItems) {
        if (difficulty.Variant == Variant.Puzzles) return (Enumerable.Empty<IElement>(), Enumerable.Empty<IElement>());
        var allItems = categories.SelectMany(c => c.items).Cast<IElement>().ToList();
        var excludedAllItems = excludedItems.ExcludeFrom(allItems, data).ToList();
        var excludedTargets = excludedItems.ExcludeFrom(this.targets, data).ToList();
        var nonTargets = excludedAllItems.Except(excludedTargets).ToList();
        var pickedItems = nonTargets.Where(i => Debug.isDebugBuild || !i.IsPlaceholder)
            .PickRandom(difficulty.ItemTypes - difficulty.TargetTypes);
        var targets = excludedTargets.Where(i => Debug.isDebugBuild || !i.IsPlaceholder)
            .PickRandom(difficulty.TargetTypes);
        pickedItems.AddRange(targets);
        return (targets, pickedItems);
    }

    static string DescribeElement(IElement element) =>
        element is Object unityObject ? unityObject.name : element?.ToString() ?? "null";
}