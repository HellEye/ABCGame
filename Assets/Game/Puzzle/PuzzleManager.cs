using System;
using System.Collections.Generic;
using Reflex.Attributes;
using UnityEngine;
using Random = UnityEngine.Random;

public class PuzzleManager : MonoBehaviour, IGameManager, IScreenSpaceBounds {
    [SerializeField] PuzzlePiece piecePrefab;
    [SerializeField] Material pieceMaterial;
    [SerializeField] SpriteRenderer borderRenderer;
    [SerializeField] PuzzleDropZone dropZonePrefab;
    [SerializeField] float borderOffset = 0.38f;

    [Header("Piece Spawning")]
    [SerializeField] MinMaxRect bounds = new(Vector2.zero, Vector2.one);

    [SerializeField] float borderClearance = 0.2f;
    [SerializeField] float spawnProtectionRadius = 0.5f;
    [SerializeField] int maxSpawnAttempts = 100;

    readonly IPuzzleGenerator generator = new SDFPuzzleGenerator();
    [Inject] PuzzleDifficulty difficulty;
    [Inject] GameLoader gameLoader;
    [Inject] PuzzleImageGroupSO group;
    List<(PuzzlePiece piece, PuzzlePieceData data)> pieces;
    [Inject] GameProgressData progressData;
    [Inject] ScreenSizeManager screenSizeManager;

    void Start() {
        var size = difficulty.dimensions;
        Debug.Assert(size.x > 0, "Puzzle size x must be positive");
        Debug.Assert(size.y > 0, "Puzzle size y must be positive");
        var image = group.PickRandomImage();
        borderRenderer.size = image.size + new Vector2(borderOffset, borderOffset);

        var puzzles = generator.Generate(size.x, size.y, image.size);
        pieces = new(size.x * size.y);
        pieceMaterial.mainTexture = image.texture;
        progressData.TotalProgress = puzzles.Count;

        SetupPieces(puzzles, image.size);
    }

    void OnDrawGizmosSelected() {
        if (borderRenderer == null) return;
        var exclusion = GetBorderExclusion();
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            new(exclusion.center.x, exclusion.center.y, borderRenderer.transform.position.z),
            exclusion.size
        );
    }


    public event Action OnGameComplete;
    public void RestartGame() => gameLoader.ReloadCurrentGameplayScene();

    public MinMaxRect Bounds => bounds;

    void SetupPieces(List<PuzzlePieceData> puzzles, Vector2 imageSize) {
        var screenArea = screenSizeManager.FromNormalizedToWorldRect(bounds);
        var exclusion = GetBorderExclusion();
        var placedPositions = new List<Vector2>(puzzles.Count);

        foreach (var puzzle in puzzles) {
            var newPiece = Instantiate(piecePrefab, transform);
            var newDropZone = Instantiate(dropZonePrefab, transform);
            var targetPos = puzzle.CenterPosition - imageSize / 2;
            newDropZone.Initialize(
                puzzle.GridPosition,
                screenSizeManager.FromWorldToNormalizedPos(targetPos),
                puzzle.CellSize
            );

            var spawnPos = RandomiseSpawnPos(puzzle.CellSize / 2f, screenArea, exclusion, placedPositions);
            placedPositions.Add(spawnPos);
            newPiece.transform.position = spawnPos;
            newPiece.Init(pieceMaterial, puzzle);
            pieces.Add((newPiece, puzzle));
            newPiece.draggable.OnDropped += dropInfo => OnPuzzleDrop(newPiece, dropInfo);
        }
    }

    /// <summary>
    ///     Area around the picture border that pieces must not overlap, including the clearance gap.
    /// </summary>
    Rect GetBorderExclusion() {
        var b = borderRenderer.bounds;
        return Rect.MinMaxRect(
            b.min.x - borderClearance,
            b.min.y - borderClearance,
            b.max.x + borderClearance,
            b.max.y + borderClearance
        );
    }

    Vector2 RandomiseSpawnPos(Vector2 halfExtent, Rect screenArea, Rect exclusion, List<Vector2> placedPositions) {
        // Keep the whole piece inside the spawn area, not just its centre
        var min = screenArea.min + halfExtent;
        var max = screenArea.max - halfExtent;
        var pos = (min + max) / 2f;
        for (var i = 0; i < maxSpawnAttempts; i++) {
            pos = new(Random.Range(min.x, max.x), Random.Range(min.y, max.y));
            if (IsValidSpawn(pos, halfExtent, exclusion, placedPositions)) return pos;
        }

        Debug.LogWarning("Could not find a valid puzzle spawn position");
        return pos;
    }

    bool IsValidSpawn(Vector2 pos, Vector2 halfExtent, Rect exclusion, List<Vector2> placedPositions) {
        var pieceRect = new Rect(pos - halfExtent, halfExtent * 2f);
        if (pieceRect.Overlaps(exclusion)) return false;
        var squaredRadius = spawnProtectionRadius * spawnProtectionRadius;
        return placedPositions.TrueForAll(p => (p - pos).sqrMagnitude > squaredRadius);
    }

    void OnPuzzleDrop(PuzzlePiece puzzlePiece, DropInfo dropInfo) {
        if (dropInfo.dropType is DropType.Correct) {
            dropInfo.draggable.collider.enabled = false;
            puzzlePiece.transform.position = puzzlePiece.transform.position.Add(z: 0.1f);
            progressData.Progress += 1f;
        }

        Debug.Log($"Progress: {progressData.Progress}/{progressData.TotalProgress}");

        if (progressData.Progress >= pieces.Count) OnGameComplete?.Invoke();
    }
}