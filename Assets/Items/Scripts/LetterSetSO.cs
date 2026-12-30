using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "LetterSet", menuName = "Items/LetterSet")]
public class LetterSetSO : ScriptableObject, ISpawnableGroup {
    [SerializeField] string groupName;
    public string letters;

    [SerializeField] [Tooltip("Text to display as a hint")]
    string targetText;

    public Difficulty difficulty;
    public Type type => typeof(LetterSetSO);
    public Difficulty Difficulty => difficulty;

    [InfoBanner("This group doesn't have enough items that are not placeholders")]

    public bool IsPlaceholder => false;

    public string Title => groupName;

    public string TargetText => targetText;

    public (IEnumerable<IElement> targets, IEnumerable<IElement> allItems) PickItems(
        IDifficulty gameDifficulty,
        MainMenuSettingsData data,
        ExcludeItemsSO excludeItems = null) {
        if (gameDifficulty.Variant == Variant.Puzzles)
            return (Enumerable.Empty<IElement>(), Enumerable.Empty<IElement>());
        var uniqueLetters = (letters ?? string.Empty).Distinct().Select(letter => new Letter(letter.ToString()))
            .ToList();
        var pickedItems = uniqueLetters.PickRandom(gameDifficulty.ItemTypes);
        var targets = pickedItems.PickRandom(gameDifficulty.TargetTypes);
        return (targets, pickedItems);
    }
}