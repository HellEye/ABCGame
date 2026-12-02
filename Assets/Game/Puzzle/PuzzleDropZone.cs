using UnityEngine;

public class PuzzleDropZone : DropZone {
    Vector2Int position;
    [SerializeField] BoxCollider2D collider;
    public void Initialize(Vector2Int gridPosition, Vector2 pos, Vector2 size) {
        position = gridPosition;
        if (placer != null)
            placer.NormalizedPosition = pos;
        collider.size = size;
    }

    public override void Drop(Draggable draggable) {
        if (draggable.TryGetComponent<PuzzlePiece>(out var puzzlePiece) && puzzlePiece.data.GridPosition == position)
            Correct(draggable);
        else
            Incorrect(draggable);
    }
}