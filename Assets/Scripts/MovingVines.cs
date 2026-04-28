using UnityEngine;

public class MovingVines : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [Tooltip("Max rotation in degrees for the root vine.")]
    public float amplitude = 15f;

    [Tooltip("Sway speed multiplier.")]
    public float speed = 1f;

    [Tooltip("Random phase offset to desynchronize instances.")]
    public float phaseOffset = 0f;

    [Tooltip("If true, children will sway with increasing phase to create a wave.")]
    public bool swayChildren = true;

    [Tooltip("Phase offset per child when swayChildren is enabled.")]
    public float childPhaseStep = 0.35f;

    [Tooltip("Amplitude falloff per child (0 = no falloff, 1 = full stop).")]
    [Range(0f, 1f)]
    public float childAmplitudeFalloff = 0.15f;

    [Tooltip("Randomize phase on Start.")]
    public bool randomizeOnStart = true;

    [Tooltip("Which local axis to rotate around.")]
    public Axis swayAxis = Axis.Z;

    [Tooltip("Apply motion in LateUpdate (useful if Animator is present).")]
    public bool useLateUpdate = true;

    [Tooltip("Use unscaled time (ignores Time.timeScale).")]
    public bool useUnscaledTime = false;

    [Tooltip("Enable simple debug logging of root angle.")]
    public bool debugLog = false;

    Quaternion initialLocalRotation;
    Transform[] childTransforms;
    Quaternion[] childInitialRotations;

    void Start()
    {
        initialLocalRotation = transform.localRotation;

        var all = GetComponentsInChildren<Transform>();
        int childrenCount = Mathf.Max(0, all.Length - 1);
        childTransforms = new Transform[childrenCount];
        childInitialRotations = new Quaternion[childrenCount];

        for (int i = 1; i < all.Length; i++)
        {
            childTransforms[i - 1] = all[i];
            childInitialRotations[i - 1] = all[i].localRotation;
        }

        if (randomizeOnStart)
            phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        if (!useLateUpdate)
            ApplySway();
    }

    void LateUpdate()
    {
        if (useLateUpdate)
            ApplySway();
    }

    void ApplySway()
    {
        float t = (useUnscaledTime ? Time.unscaledTime : Time.time) * speed;
        float rootAngle = Mathf.Sin(t + phaseOffset) * amplitude;
        Quaternion delta = Quaternion.identity;
        switch (swayAxis)
        {
            case Axis.X: delta = Quaternion.Euler(rootAngle, 0f, 0f); break;
            case Axis.Y: delta = Quaternion.Euler(0f, rootAngle, 0f); break;
            case Axis.Z: delta = Quaternion.Euler(0f, 0f, rootAngle); break;
        }
        transform.localRotation = initialLocalRotation * delta;

        if (debugLog)
            Debug.Log($"{name} rootAngle={rootAngle:F2}");

        if (!swayChildren || childTransforms == null) return;

        for (int i = 0; i < childTransforms.Length; i++)
        {
            float childPhase = t + phaseOffset + (i + 1) * childPhaseStep;
            float falloff = 1f - Mathf.Clamp01(childAmplitudeFalloff * (i + 1));
            float angle = Mathf.Sin(childPhase) * amplitude * falloff;
            Quaternion childDelta;
            switch (swayAxis)
            {
                case Axis.X: childDelta = Quaternion.Euler(angle, 0f, 0f); break;
                case Axis.Y: childDelta = Quaternion.Euler(0f, angle, 0f); break;
                default: childDelta = Quaternion.Euler(0f, 0f, angle); break;
            }
            childTransforms[i].localRotation = childInitialRotations[i] * childDelta;
        }
    }
}
