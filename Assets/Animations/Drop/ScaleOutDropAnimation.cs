using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

[CreateAssetMenu(menuName = "Animations/Scale Out", fileName = "ScaleOut")]
public class ScaleOutDropAnimation : DropAnimation {
    [SerializeField] SerializableMotionSettings<Vector3, NoOptions> motion = new() {
        Duration = 0.5f,
        Ease = Ease.InOutCubic
    };

    protected override DropType SupportedDropTypes => DropType.Correct;

    protected override UniTask PlayInternal(Transform target, DropInfo dropInfo, CancellationToken token) =>
        LMotion.Create(motion with { StartValue = target.localScale, EndValue = Vector3.zero })
            .BindToLocalScale(target)
            .ToUniTask(token);
}

