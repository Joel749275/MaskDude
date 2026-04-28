using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SpinTransitionLayer : TransitionLayer
{
    private Image image;
    private RectTransform rt;
    private Coroutine tween;
    private float coverScale = 1f; // multiplier so rotated image always covers parent

    [Header("Spin Settings")]
    [SerializeField] private float spinDegrees = 360f; // varv vid in/ut

    [Header("Cover Settings")]
    [Tooltip("Extra multiplier on top of the minimal cover scale. Increase to remove gaps when rotating.")]
    [SerializeField] private float coverMultiplier = 1.15f;

    public override void Show(float time, float delay)
    {
        gameObject.SetActive(true);
        IsDone = false;
        Progress = 0f;
        // Recompute in case parent/layout changed before showing
        ComputeCoverScale();
        tween = StartCoroutine(ShowTween(time, delay));
    }

    public override void Hide(float time, float delay)
    {
        IsDone = false;
        Progress = 0f;
        // Recompute in case parent/layout changed before hiding
        ComputeCoverScale();
        tween = StartCoroutine(HideTween(time, delay));
    }

    public override void ShowImmediately()
    {
        InterruptTweening();
        SetState(0f, 1f);
        gameObject.SetActive(true);
    }

    public override void HideImmediately()
    {
        InterruptTweening();
        SetState(0f, 0f);
        gameObject.SetActive(false);
    }

    void Awake()
    {
        image = GetComponent<Image>();
        rt = transform as RectTransform;
        ComputeCoverScale();
    }

    void OnEnable()
    {
        if (rt == null) return;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Recompute after layout anchors set and force canvas update so rect sizes are correct
        ComputeCoverScale();

        // Ensure the transform starts at the cover scale when enabled (scale animation multiplies this)
        rt.localScale = new Vector3(coverScale, coverScale, 1f);
    }

    private void InterruptTweening()
    {
        if (tween != null) { StopCoroutine(tween); tween = null; }
        Progress = 1f;
        IsDone = true;
    }

    // Snurrar IN: skalar 0→1 och roterar -spinDegrees→0
    private IEnumerator ShowTween(float time, float delay)
    {
        SetState(-spinDegrees, 0f);
        yield return new WaitForSecondsRealtime(delay);

        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            Progress = Mathf.Clamp01(t / time);
            float eased = EaseOutBack(Progress);          // "studsar" lite in
            SetState(Mathf.Lerp(-spinDegrees, 0f, eased),
                     Mathf.Clamp01(eased));
            yield return null;
        }

        SetState(0f, 1f);
        Progress = 1f;
        IsDone = true;
        tween = null;
        InvokeAndClearCallback();
    }

    // Snurrar UT: skalar 1→0 och roterar 0→spinDegrees
    private IEnumerator HideTween(float time, float delay)
    {
        SetState(0f, 1f);
        yield return new WaitForSecondsRealtime(delay);

        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            Progress = Mathf.Clamp01(t / time);
            float eased = EaseInBack(Progress);           // "drar sig" lite tillbaka
            SetState(Mathf.Lerp(0f, spinDegrees, Progress),
                     Mathf.Clamp01(1f - eased));
            yield return null;
        }

        SetState(0f, 0f);
        Progress = 1f;
        IsDone = true;
        tween = null;
        gameObject.SetActive(false);
        InvokeAndClearCallback();
    }

    // Sätter både rotation och skala i ett anrop
    private void SetState(float angle, float scale)
    {
        if (rt != null)
        {
            rt.localEulerAngles = new Vector3(0f, 0f, angle);
            // Multiply animated scale by coverScale so rotation never exposes background
            float actual = scale * coverScale;
            rt.localScale = new Vector3(actual, actual, 1f);
        }
    }

    // Recompute minimal cover scale and apply coverMultiplier
    private void ComputeCoverScale()
    {
        if (rt == null) return;

        // Force layout to get valid rect sizes
        Canvas.ForceUpdateCanvases();

        RectTransform parentRT = rt.parent as RectTransform;
        float w = 0f, h = 0f;
        if (parentRT != null)
        {
            w = parentRT.rect.width;
            h = parentRT.rect.height;
        }

        if (w <= 0f || h <= 0f)
        {
            w = rt.rect.width;
            h = rt.rect.height;
        }

        if (w > 0f && h > 0f)
        {
            float diagonal = Mathf.Sqrt(w * w + h * h);
            float maxDim = Mathf.Max(w, h);
            float baseCover = maxDim > 0f ? diagonal / maxDim : 1f;
            if (baseCover < 1f) baseCover = 1f;
            coverScale = baseCover * Mathf.Max(0.001f, coverMultiplier);
        }
        else
        {
            coverScale = Mathf.Max(0.001f, coverMultiplier);
        }
    }

    // Easing: studsar lite när det snurrar in
    private static float EaseOutBack(float t)
    {
        const float c = 1.70158f;
        float t1 = t - 1f;
        return 1f + (c + 1f) * t1 * t1 * t1 + c * t1 * t1;
    }

    // Easing: drar sig tillbaka lite när det snurrar ut
    private static float EaseInBack(float t)
    {
        const float c = 1.70158f;
        return (c + 1f) * t * t * t - c * t * t;
    }
}