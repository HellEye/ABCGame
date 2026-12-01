using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

[CreateAssetMenu(menuName = "Animations/Move To Target", fileName = "MoveToTarget")]
public class MoveToTargetDropAnimation : DropAnimation {
    [SerializeField] SerializableMotionSettings<Vector3, NoOptions> motion = new() {
        Duration = 0.1f,
        Ease = Ease.InOutCubic
    };

    // Needs a real target position, so it is only valid for correct drops.
    protected override DropType SupportedDropTypes => DropType.Correct | DropType.Incorrect;

    protected override UniTask PlayInternal(Transform target, DropInfo dropInfo, CancellationToken token) =>
        LMotion.Create(motion with { StartValue = target.position, EndValue = dropInfo.targetPos })
            .BindToPosition(target)
            .ToUniTask(token);
}