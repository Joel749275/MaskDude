using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Interactivebutton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Hover")]
    [Tooltip("Multiplier applied to the original scale when hovering")]
    public float hoverScaleMultiplier = 1.08f;
    public float transitionDuration = 0.12f;
    public Color hoverTint = Color.white;

    [Header("Click / Extra")]
    public ParticleSystem clickParticles;
    public AudioClip clickSound;
    public float clickPulse = 1.15f;
    public float clickPulseDuration = 0.14f;

    AudioSource audioSource;
    Vector3 originalScale;
    bool isPointerOver;
    Coroutine scaleRoutine;
    Image uiImage;
    Renderer rendererComponent;
    Color originalColor;

    void Awake()
    {
        originalScale = transform.localScale;
        uiImage = GetComponent<Image>();
        rendererComponent = GetComponent<Renderer>();

        if (uiImage != null)
            originalColor = uiImage.color;
        else if (rendererComponent != null && rendererComponent.material.HasProperty("_Color"))
            originalColor = rendererComponent.material.color;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && clickSound != null)
            audioSource = gameObject.AddComponent<AudioSource>();
        if (audioSource != null) audioSource.playOnAwake = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        StartScale(originalScale * hoverScaleMultiplier, transitionDuration);
        SetTint(hoverTint);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        StartScale(originalScale, transitionDuration);
        ResetTint();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(PulseCoroutine());

        if (clickParticles != null)
        {
            var ps = Instantiate(clickParticles, transform.position, Quaternion.identity, transform);
            ps.Play();
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }

        if (clickSound != null && audioSource != null)
        {
            audioSource.clip = clickSound;
            audioSource.Play();
        }
    }

    void StartScale(Vector3 target, float duration)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleCoroutine(target, duration));
    }

    System.Collections.IEnumerator ScaleCoroutine(Vector3 target, float duration)
    {
        Vector3 start = transform.localScale;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        transform.localScale = target;
        scaleRoutine = null;
    }

    System.Collections.IEnumerator PulseCoroutine()
    {
        Vector3 start = transform.localScale;
        Vector3 peak = originalScale * clickPulse;
        float half = clickPulseDuration * 0.5f;
        float t = 0f;

        // scale up
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(start, peak, Mathf.SmoothStep(0f, 1f, t / half));
            yield return null;
        }

        // scale down to either hover (multiplied) or original
        t = 0f;
        Vector3 target = isPointerOver ? originalScale * hoverScaleMultiplier : originalScale;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(peak, target, Mathf.SmoothStep(0f, 1f, t / half));
            yield return null;
        }

        transform.localScale = target;
        scaleRoutine = null;
    }

    void SetTint(Color c)
    {
        if (uiImage != null)
            uiImage.color = c;
        else if (rendererComponent != null && rendererComponent.material.HasProperty("_Color"))
            rendererComponent.material.color = c;
    }

    void ResetTint()
    {
        if (uiImage != null)
            uiImage.color = originalColor;
        else if (rendererComponent != null && rendererComponent.material.HasProperty("_Color"))
            rendererComponent.material.color = originalColor;
    }
}
