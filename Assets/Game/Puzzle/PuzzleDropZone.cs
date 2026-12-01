using UnityEngine;

public class PuzzleDropZone : DropZone {
    Vector2Int position;

    public void Initialize(Vector2Int position, Vector2 pos) {
        this.position = position;
        if (placer != null)
            placer.NormalizedPosition = pos;
    }

    public override void Drop(Draggable draggable) {
        if (draggable.TryGetComponent<PuzzlePiece>(out var puzzlePiece) && puzzlePiece.data.GridPosition == position)
            Correct(draggable);
        else
            Incorrect(draggable);
    }
}