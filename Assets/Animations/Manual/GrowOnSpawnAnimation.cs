using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

[CreateAssetMenu(menuName = "Animations/Grow On Spawn", fileName = "GrowOnSpawn")]
public class GrowOnSpawnAnimation : ManualAnimation {
    [SerializeField] SerializableMotionSettings<Vector3, NoOptions> motion = new() {
        Duration = 0.5f,
        Ease = Ease.InCubic
    };

    protected override UniTask PlayInternal(Transform target, CancellationToken token) =>
        LMotion.Create(motion with { StartValue = Vector3.zero, EndValue = target.localScale })
            .BindToLocalScale(target)
            .ToUniTask(token);
}

