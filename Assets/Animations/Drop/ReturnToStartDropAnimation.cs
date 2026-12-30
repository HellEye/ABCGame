using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

[CreateAssetMenu(menuName = "Animations/Return To Start", fileName = "ReturnToStart")]
public class ReturnToStartDropAnimation : DropAnimation {
    [SerializeField] SerializableMotionSettings<Vector3, NoOptions> motion = new() {
        Duration = 0.2f,
        Ease = Ease.InOutSine
    };

    // Empty and incorrect drops both return to where the drag started.
    protected override DropType SupportedDropTypes => DropType.Empty | DropType.Incorrect;

    protected override UniTask PlayInternal(Transform target, DropInfo dropInfo, CancellationToken token) =>
        LMotion.Create(motion with { StartValue = target.position, EndValue = dropInfo.startPos })
            .BindToPosition(target)
            .ToUniTask(token);
}

