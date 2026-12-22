using System;
using System.Collections;
using UnityEngine;

public class SlotReel : MonoBehaviour
{
    [SerializeField] private RectTransform[] icons;
    [SerializeField] private float iconSpacing = 155f;

    public int CurrentIndex { get; private set; } // Index of the symbol currently visible in the mask area (0 = 7, 1 = Cherry, 2 = Bell, 3 = Bar).
    public int SymbolCount => icons.Length;

    // Virtual downward scroll distance along the reel strip (always normalized to [0, LoopHeight) when idle).
    private float scrollOffset;
    private float LoopHeight => icons.Length * iconSpacing;

    private void Start()
    {
        CurrentIndex = UnityEngine.Random.Range(0, icons.Length);
        scrollOffset = CurrentIndex * iconSpacing;
        UpdateIcons();
    }

    public void SpinTo(int targetIndex, float duration, int extraLoops, Action onDone = null)
    {
        StartCoroutine(SpinRoutine(targetIndex, duration, extraLoops, onDone));
    }

    public string GetCurrentSymbolName() => icons[CurrentIndex].name;

    private IEnumerator SpinRoutine(int targetIndex, float duration, int extraLoops, Action onDone)
    {
        float start = scrollOffset;

        // Assumes scrollOffset is normalized inside [0, LoopHeight) and extraLoops >= 1,
        // guaranteeing target > start so the reel always scrolls forward/downward before stopping at targetIndex.
        float target = extraLoops * LoopHeight + targetIndex * iconSpacing;

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            // Cubic ease-out: 1 - (1 - u)^3 starts at full speed and smoothly brakes to a stop at t == duration.
            float ease = 1f - Mathf.Pow(1f - t / duration, 3f);
            scrollOffset = Mathf.Lerp(start, target, ease);
            UpdateIcons();
            yield return null;
        }

        // Snap exactly to the target and fold scrollOffset back into [0, LoopHeight)
        // so repeated spins never accumulate huge float values or lose precision.
        scrollOffset = Mathf.Repeat(target, LoopHeight);
        UpdateIcons();

        CurrentIndex = targetIndex;
        onDone?.Invoke();
    }

    private void UpdateIcons()
    {
        float half = LoopHeight * 0.5f;

        for (int i = 0; i < icons.Length; i++)
        {
            // Conveyor-belt wrap: Mathf.Repeat maps into [0, LoopHeight). Shifting by +half before and -half after
            // recentres the range to [-half, +half), teleporting icons from below the mask back above it seamlessly.
            float y = Mathf.Repeat(i * iconSpacing - scrollOffset + half, LoopHeight) - half;
            icons[i].anchoredPosition = new Vector2(0f, y);
        }
    }
}