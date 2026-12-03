using UnityEngine;

public class PuzzlePiece : MonoBehaviour {
    public MeshRenderer meshRenderer;
    [SerializeField] MeshFilter meshFilter;
    [SerializeField] BoxCollider2D boxCollider;
    [SerializeField] public Draggable draggable;
    public PuzzlePieceData data;


    public void Init(Material material, PuzzlePieceData data) {
        meshFilter.mesh = data.Mesh;
        meshRenderer.material = material;
        boxCollider.size = new(data.Bounds.size.x, data.Bounds.size.y);
        this.data = data;
        var block = new MaterialPropertyBlock();
        data.ApplyTo(block);
        meshRenderer.SetPropertyBlock(block);
    }
}