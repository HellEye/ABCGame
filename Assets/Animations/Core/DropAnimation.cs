using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Base for animations played in response to a drop. Subclasses declare which drop types they support.
/// </summary>
public abstract class DropAnimation : ScriptableObject {
    /// <summary>Drop types this animation can meaningfully play for.</summary>
    protected abstract DropType SupportedDropTypes { get; }

    public UniTask Play(Transform target, DropInfo dropInfo, CancellationToken token) {
        if ((SupportedDropTypes & dropInfo.dropType) == 0) {
            Debug.LogError(
                $"{name} does not support {dropInfo.dropType} drops (supports {SupportedDropTypes}). Check the controller's drop type selection.",
                this);
            return UniTask.CompletedTask;
        }

        return PlayInternal(target, dropInfo, token);
    }

    protected abstract UniTask PlayInternal(Transform target, DropInfo dropInfo, CancellationToken token);
}

