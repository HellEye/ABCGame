using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class ImageData {
    [Tooltip("The size of the image in world units. Preserve the aspect ratio, otherwise the image will be stretched")]
    public Vector2 size;

    public Texture2D texture;
}

[CreateAssetMenu(fileName = "PuzzleImageGroup", menuName = "Puzzle/Image Group")]
public class PuzzleImageGroupSO : ScriptableObject, ISpawnableGroup {
    [SerializeField] string groupName;

    [SerializeField] [Tooltip("Text to display as a hint")]
    string targetText;

    public List<ImageData> images;

    [SerializeField] Difficulty difficulty;

    public bool IsPlaceholder => images.Count == 0;

    public Type type => typeof(PuzzleImageGroupSO);
    public Difficulty Difficulty => difficulty;
    public string Title => groupName;
    public string TargetText => targetText;

    public (IEnumerable<IElement> targets, IEnumerable<IElement> allItems) PickItems(IDifficulty difficulty,
        MainMenuSettingsData settings, ExcludeItemsSO excludeItems = null) {
        if (difficulty.Variant != Variant.Puzzles)
            throw new ArgumentException(
                $"{nameof(PuzzleImageGroupSO)} only supports {Variant.Puzzles} variant, got {difficulty.Variant}",
                nameof(difficulty));
        return (Enumerable.Empty<IElement>(), Enumerable.Empty<IElement>());
    }

    public ImageData PickRandomImage() => images.PickRandom();
}