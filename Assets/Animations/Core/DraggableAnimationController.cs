using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class DropAnimationEntry {
    [Tooltip("Drop types this animation should play for.")]
    public DropType playOn = DropType.Empty;

    public DropAnimation animation;
}

[Serializable]
public class KeyedManualAnimation {
    [Tooltip("Key used to play this animation via PlayManualAnimations(string[]).")]
    public string key;

    public ManualAnimation animation;
}

[Serializable]
public class ConditionalDropEvent {
    public DropType outcomes = DropType.Empty;
    public UnityEvent onMatch;

    public void TryInvoke(DropInfo info) {
        if ((outcomes & info.dropType) != 0)
            onMatch?.Invoke();
    }
}

[RequireComponent(typeof(Draggable))]
public class DraggableAnimationController : MonoBehaviour {
    [SerializeField] Draggable draggable;
    [SerializeField] List<DropAnimationEntry> dropAnimations = new();
    [SerializeField] List<KeyedManualAnimation> manualAnimations = new();
    [SerializeField] List<ConditionalDropEvent> conditionalDropEvents = new();
    CancellationTokenSource cts = new();

    void OnEnable() {
        draggable.OnDropped += HandleDropped;
        draggable.OnPickedUp += CancelAnimations;
        OnDropAnimationsComplete += SendConditionalDropEvents;
    }

    void OnDisable() {
        draggable.OnDropped -= HandleDropped;
        draggable.OnPickedUp -= CancelAnimations;
        CancelAnimations();
    }

    void OnDestroy() {
        cts.Cancel();
        cts.Dispose();
    }

    void SendConditionalDropEvents(DropInfo dropInfo) {
        foreach (var conditional in conditionalDropEvents) conditional.TryInvoke(dropInfo);
    }

    /// <summary>Raised once every drop animation for a drop has finished (not raised if cancelled).</summary>
    public event Action<DropInfo> OnDropAnimationsComplete;

    void HandleDropped(DropInfo dropInfo) => PlayDropAnimations(dropInfo).Forget();

    public UniTask PlayDropAnimations(DropInfo dropInfo) {
        var tasks = new List<UniTask>();
        foreach (var entry in dropAnimations) {
            if (entry.animation == null || (entry.playOn & dropInfo.dropType) == 0) continue;
            tasks.Add(entry.animation.Play(transform, dropInfo, cts.Token));
        }

        return WaitForDropAndNotify(tasks, dropInfo);
    }

    /// <summary>Plays every manual animation on this controller.</summary>
    public UniTask PlayManualAnimations() => PlayManual(manualAnimations.Select(entry => entry.animation));

    /// <summary>Plays the manual animations on this controller whose keys match. Unknown keys are logged as warnings.</summary>
    public UniTask PlayManualAnimations(params string[] keys) {
        var selected = new List<ManualAnimation>();
        foreach (var key in keys) {
            var match = manualAnimations.Find(entry => entry.key == key);
            if (match?.animation == null) {
                Debug.LogWarning($"No manual animation with key '{key}' on {name}.", this);
                continue;
            }

            selected.Add(match.animation);
        }

        return PlayManual(selected);
    }

    /// <summary>Plays the given manual animations directly.</summary>
    public UniTask PlayManualAnimations(params ManualAnimation[] animations) => PlayManual(animations);

    public void CancelAnimations() {
        cts.Cancel();
        cts = new();
    }

    UniTask PlayManual(IEnumerable<ManualAnimation> animations) {
        var tasks = new List<UniTask>();
        foreach (var manual in animations) {
            if (manual == null) continue;
            tasks.Add(manual.Play(transform, cts.Token));
        }

        // Manual calls are awaited by the caller, so cancellation propagates to them.
        return WaitForAll(tasks);
    }

    static UniTask WaitForAll(List<UniTask> tasks) => tasks.Count == 0 ? UniTask.CompletedTask : UniTask.WhenAll(tasks);

    async UniTask WaitForDropAndNotify(List<UniTask> tasks, DropInfo dropInfo) {
        try {
            await WaitForAll(tasks);
        }
        catch (OperationCanceledException) {
            return;
        }

        OnDropAnimationsComplete?.Invoke(dropInfo);
    }

    /// <summary>
    ///     Destroys this controller's game object.
    ///     Used with ConditionalDropEvents
    /// </summary>
    public void DestroySelf() => Destroy(gameObject);
}