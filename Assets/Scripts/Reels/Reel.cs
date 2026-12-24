using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One scrolling reel. Five cells ordered top to bottom; the middle three are visible
/// and cell 2 is the payline. Cells are recycled to give an endless strip.
/// </summary>
public class Reel : MonoBehaviour
{
    private const int PaylineIndex = 2;

    [SerializeField] private Image[] cells = new Image[5];
    [SerializeField] private float cellHeight = 200f;
    [SerializeField] private int spinSteps = 20;          // Symbols scrolled per spin
    [SerializeField] private float spinDuration = 2f;     // Stagger this per reel
    [SerializeField] private float bounce = 0.25f;        // Fraction of a cell

    private SymbolPicker _picker;

    public void Initialise(SymbolPicker picker)
    {
        _picker = picker;
        foreach (var cell in cells) cell.sprite = _picker.Pick().sprite;
        Place(0f);
    }

    /// <summary>Spins and lands the given symbol on the payline.</summary>
    public IEnumerator Spin(SymbolData result)
    {
        int stepsDone = 0;
        float end = spinSteps * cellHeight;
        float overshoot = bounce * cellHeight;

        void ScrollTo(float distance)
        {
            int steps = Mathf.Clamp(Mathf.FloorToInt(distance / cellHeight), 0, spinSteps);
            while (stepsDone < steps)
            {
                stepsDone++;
                for (int i = cells.Length - 1; i > 0; i--) cells[i].sprite = cells[i - 1].sprite;

                // A symbol added at the top needs PaylineIndex more steps to reach the payline.
                bool isResult = stepsDone == spinSteps - PaylineIndex;
                cells[0].sprite = isResult ? result.sprite : _picker.Pick().sprite;
            }
            Place(distance - stepsDone * cellHeight);
        }

        yield return Tween(0f, -overshoot, 0.15f, ScrollTo);                    // Wind-up
        yield return Tween(-overshoot, end + overshoot, spinDuration, ScrollTo); // Spin and slow
        yield return Tween(end + overshoot, end, 0.2f, ScrollTo);               // Settle
    }

    private static IEnumerator Tween(float from, float to, float duration, System.Action<float> apply)
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float t = time / duration;
            float eased = t * t * t * (t * (6f * t - 15f) + 10f);   // Smootherstep
            apply(Mathf.LerpUnclamped(from, to, eased));
            yield return null;
        }
        apply(to);
    }

    private void Place(float offset)
    {
        for (int i = 0; i < cells.Length; i++)
            cells[i].rectTransform.anchoredPosition =
                new Vector2(0f, (PaylineIndex - i) * cellHeight - offset);
    }
}
