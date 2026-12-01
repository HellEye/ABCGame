using UnityEngine;
using UnityEngine.UIElements;

public partial class CustomProgress {
    VisualElement fill;
    Label label;

    void InitializeContinuous() {
        var container = new VisualElement();
        container.AddToClassList("progress-continuous");

        fill = new VisualElement();
        fill.AddToClassList("progress-fill");
        container.Add(fill);

        label = new Label();
        label.AddToClassList("progress-label");
        label.pickingMode = PickingMode.Ignore;
        container.Add(label);

        Add(container);
        UpdateContinuous();
    }

    float GetRatio() {
        if (Mathf.Approximately(min, max)) return value >= max ? 1f : 0f;
        return Mathf.Clamp01(Mathf.InverseLerp(min, max, value));
    }

    void UpdateContinuous() {
        if (fill == null || label == null) return;
        var ratio = GetRatio();
        fill.style.width = Length.Percent(ratio * 100f);
        label.text = $"{ratio * 100f:0}%";
    }
}
