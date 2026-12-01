using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Base for animations that are triggered manually (e.g. on spawn) and take no drop information.
/// </summary>
public abstract class ManualAnimation : ScriptableObject {
    public UniTask Play(Transform target, CancellationToken token) => PlayInternal(target, token);

    protected abstract UniTask PlayInternal(Transform target, CancellationToken token);
}

