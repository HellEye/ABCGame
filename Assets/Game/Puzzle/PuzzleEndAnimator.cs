using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using LitMotion;
using UnityEngine;

public class PuzzleEndAnimator : MonoBehaviour {
    static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

    [Tooltip("Delay between each diagonal step of the wave, in seconds.")] [SerializeField]
    float stepInterval = 0.1f;

    [Tooltip("Duration of each piece's animation, in seconds.")] [SerializeField]
    float duration = 0.4f;

    [Tooltip("Scale multiplier at the peak of the pulse.")] [SerializeField]
    float peakScale = 1.15f;

    [SerializeField] Ease ease = Ease.Linear;

    public async UniTask Play(List<(PuzzlePiece piece, PuzzlePieceData data)> pieces) {
        var animations = new List<UniTask>(pieces.Count);
        foreach (var (piece, data) in pieces) {
            // Pieces on the same anti-diagonal (x + y) start together, forming a diagonal wave
            var diagonalIndex = data.GridPosition.x + data.GridPosition.y;
            animations.Add(Animate(piece, diagonalIndex * stepInterval));
        }

        await UniTask.WhenAll(animations);
    }

    UniTask Animate(PuzzlePiece piece, float delay) {
        var meshRenderer = piece.meshRenderer;
        var block = new MaterialPropertyBlock();
        meshRenderer.GetPropertyBlock(block);
        var startOutlineWidth = meshRenderer.sharedMaterial.GetFloat(OutlineWidthId);
        var baseScale = piece.transform.localScale;

        return LMotion.Create(0f, 1f, duration)
            .WithDelay(delay)
            .WithEase(ease)
            .Bind(t => {
                // Sine pulse: 0 -> peak -> 0 over the animation
                var pulse = Mathf.Sin(t * Mathf.PI);
                piece.transform.localScale = baseScale * Mathf.Lerp(1f, peakScale, pulse);

                // An outline width of 0 disables the outline in the shader
                block.SetFloat(OutlineWidthId, Mathf.Lerp(startOutlineWidth, 0f, t));
                meshRenderer.SetPropertyBlock(block);
            })
            .ToUniTask(destroyCancellationToken);
    }
}