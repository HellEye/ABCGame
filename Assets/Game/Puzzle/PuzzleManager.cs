using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using UnityEngine;

public class PuzzleManager : MonoBehaviour, IGameManager, IScreenSpaceBounds {
    [SerializeField] Material pieceMaterial;
    [SerializeField] SpriteRenderer borderRenderer;
    [SerializeField] float borderOffset = 0.38f;
    [SerializeField] PuzzleSpawner spawner = new();
    [SerializeField] PuzzleEndAnimator endAnimator;
    readonly IPuzzleGenerator generator = new SDFPuzzleGenerator();
    [Inject] PuzzleDifficulty difficulty;
    [Inject] GameLoader gameLoader;
    [Inject] PuzzleImageGroupSO group;
    List<(PuzzlePiece piece, PuzzlePieceData data)> pieces;
    [Inject] GameProgressData progressData;
    [Inject] ScreenSizeManager screenSizeManager;

    void Start() {
        var size = difficulty.dimensions;
        spawner.Init(screenSizeManager);

        Debug.Assert(size.x > 0, "Puzzle size x must be positive");
        Debug.Assert(size.y > 0, "Puzzle size y must be positive");
        var image = group.PickRandomImage();
        borderRenderer.size = image.size + new Vector2(borderOffset, borderOffset);

        var puzzles = generator.Generate(size.x, size.y, image.size);
        pieceMaterial.mainTexture = image.texture;
        progressData.TotalProgress = puzzles.Count;

        pieces = spawner.Spawn(puzzles, image.size, pieceMaterial, borderRenderer, transform);
        foreach (var (piece, _) in pieces)
            piece.draggable.OnDropped += dropInfo => OnPuzzleDrop(piece, dropInfo).Forget();
    }

    void OnDrawGizmosSelected() {
        if (borderRenderer == null || spawner == null) return;
        var exclusion = spawner.GetBorderExclusion(borderRenderer);
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            new(exclusion.center.x, exclusion.center.y, borderRenderer.transform.position.z),
            exclusion.size
        );
    }


    public event Action OnGameComplete;
    public void RestartGame() => gameLoader.ReloadCurrentGameplayScene();

    public MinMaxRect Bounds => spawner.Bounds;

    async UniTask OnPuzzleDrop(PuzzlePiece puzzlePiece, DropInfo dropInfo) {
        if (dropInfo.dropType is DropType.Correct) {
            dropInfo.draggable.collider.enabled = false;
            puzzlePiece.transform.position = puzzlePiece.transform.position.Add(z: 0.1f);
            progressData.Progress += 1f;
        }

        Debug.Log($"Progress: {progressData.Progress}/{progressData.TotalProgress}");

        if (progressData.Progress >= pieces.Count) {
            await endAnimator.Play(pieces);
            await UniTask.Delay(TimeSpan.FromSeconds(0.2f));
            OnGameComplete?.Invoke();
        }
    }
}