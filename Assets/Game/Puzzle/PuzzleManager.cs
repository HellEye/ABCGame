using System;
using System.Collections.Generic;
using Reflex.Attributes;
using UnityEngine;

public class PuzzleManager : MonoBehaviour, IGameManager {
    [SerializeField] Vector2Int size;
    [SerializeField] PuzzlePiece piecePrefab;
    [SerializeField] Material pieceMaterial;
    [SerializeField] SpriteRenderer borderRenderer;
    [SerializeField] PuzzleDropZone dropZonePrefab;
    [SerializeField] float borderOffset = 0.38f;
    readonly IPuzzleGenerator generator = new SDFPuzzleGenerator();
    [Inject] GameLoader gameLoader;
    [Inject] PuzzleImageGroupSO group;
    List<(PuzzlePiece piece, PuzzlePieceData data)> pieces;
    [Inject] GameProgressData progressData;
    [Inject] ScreenSizeManager screenSizeManager;

    void Start() {
        Debug.Assert(size.x > 0, "Puzzle size x must be positive");
        Debug.Assert(size.y > 0, "Puzzle size y must be positive");
        var image = group.PickRandomImage();
        borderRenderer.size = image.size + new Vector2(borderOffset, borderOffset);

        var puzzles = generator.Generate(size.x, size.y, image.size);
        pieces = new(size.x * size.y);
        pieceMaterial.mainTexture = image.texture;

        SetupPieces(puzzles, image.size);
    }


    public event Action OnGameComplete;
    public void RestartGame() => gameLoader.ReloadCurrentGameplayScene();

    void SetupPieces(List<PuzzlePieceData> puzzles, Vector2 imageSize) {
        foreach (var puzzle in puzzles) {
            var newPiece = Instantiate(piecePrefab, transform);
            var newDropZone = Instantiate(dropZonePrefab, transform);
            newDropZone.Initialize(
                puzzle.GridPosition,
                screenSizeManager.FromWorldToNormalizedPos(puzzle.CenterPosition - imageSize / 2));
            newPiece.transform.position = puzzle.CenterPosition - imageSize / 2;
            newPiece.Init(pieceMaterial, puzzle);
            pieces.Add((newPiece, puzzle));
            newPiece.draggable.OnDropped += dropInfo => OnPuzzleDrop(newPiece, dropInfo);
        }
    }

    void OnPuzzleDrop(PuzzlePiece puzzlePiece, DropInfo dropInfo) {
        if (dropInfo.dropType is DropType.Correct) {
            dropInfo.draggable.collider.enabled = false;
            puzzlePiece.transform.position = puzzlePiece.transform.position.Add(z: 0.1f);
            progressData.Progress += 1f;
        }

        if (progressData.Progress >= pieces.Count) OnGameComplete?.Invoke();
    }
}