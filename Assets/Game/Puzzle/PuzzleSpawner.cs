using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

[Serializable]
public class PuzzleSpawner {
    [SerializeField] PuzzlePiece piecePrefab;
    [SerializeField] PuzzleDropZone dropZonePrefab;
    [SerializeField] MinMaxRect bounds = new(Vector2.zero, Vector2.one);
    [SerializeField] float borderClearance = 0.2f;
    [SerializeField] float spawnProtectionRadius = 0.5f;
    [SerializeField] int maxSpawnAttempts = 100;

    ScreenSizeManager screenSizeManager;

    public MinMaxRect Bounds => bounds;

    public void Init(ScreenSizeManager screenSizeManager) => this.screenSizeManager = screenSizeManager;

    public List<(PuzzlePiece piece, PuzzlePieceData data)> Spawn(
        List<PuzzlePieceData> puzzles,
        Vector2 imageSize,
        Material pieceMaterial,
        SpriteRenderer borderRenderer,
        Transform parent
    ) {
        var screenArea = screenSizeManager.FromNormalizedToWorldRect(bounds);
        var exclusion = GetBorderExclusion(borderRenderer);
        var placedPositions = new List<Vector2>(puzzles.Count);
        var pieces = new List<(PuzzlePiece piece, PuzzlePieceData data)>(puzzles.Count);

        foreach (var puzzle in puzzles) {
            var newPiece = Object.Instantiate(piecePrefab, parent);
            var newDropZone = Object.Instantiate(dropZonePrefab, parent);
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
        }

        return pieces;
    }

    /// <summary>
    ///     Area around the picture border that pieces must not overlap, including the clearance gap.
    /// </summary>
    public Rect GetBorderExclusion(SpriteRenderer borderRenderer) {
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
}