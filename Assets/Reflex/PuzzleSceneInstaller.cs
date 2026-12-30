using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using Resolution = Reflex.Enums.Resolution;

public class PuzzleSceneInstaller : MonoBehaviour, IInstaller {
    [SerializeField] PuzzleManager puzzleManager;
    [SerializeField] ScreenSizeManager screenSizeManager;

    public void InstallBindings(ContainerBuilder builder) {
        // GameUIManager needs this; it's empty for the Puzzles variant.
        builder.RegisterType<ItemContainer>(
            Lifetime.Singleton,
            Resolution.Eager,
            typeof(IRandomItemContainer),
            typeof(ItemContainer));
        builder.RegisterValue(puzzleManager, new[] { typeof(PuzzleManager), typeof(IGameManager) });
        builder.RegisterValue(screenSizeManager);
    }
}