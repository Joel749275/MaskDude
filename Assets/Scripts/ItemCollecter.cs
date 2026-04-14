using TMPro;
using UnityEngine;
using System.Collections;

public class ItemCollecter : MonoBehaviour
{
    [SerializeField] private AudioSource fruitSound;
    [SerializeField] private TextMeshProUGUI text;

    [SerializeField] private string fruitDespawnTrigger = "Despawn";
    [SerializeField] private float despawnDelay = 0.6f;

    private int points = 0;
    private int totalFruits = 0;

    private Coroutine messageCoroutine;

    public int Collected => points;
    public int TotalFruits => totalFruits;

    private void Start()
    {
        // Count all fruit GameObjects in the level at start
        totalFruits = GameObject.FindGameObjectsWithTag("Fruit").Length;
        UpdateText();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Fruit")) return;

        points++;
        UpdateText();
        if (fruitSound != null) fruitSound.Play();

        var col = collision.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        var anim = collision.GetComponent<Animator>();
        if (anim != null)
        {
            // Ensure animator always animates (useful if fruit goes offscreen)
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // Debug info to Console so you can verify trigger is sent
            Debug.Log($"[ItemCollecter] Setting trigger '{fruitDespawnTrigger}' on {collision.name}");

            // Optional: warn if parameter missing
            bool hasTrigger = false;
            foreach (var p in anim.parameters)
            {
                if (p.type == AnimatorControllerParameterType.Trigger && p.name == fruitDespawnTrigger) { hasTrigger = true; break; }
            }
            if (!hasTrigger) Debug.LogWarning($"Animator on {collision.name} has no Trigger parameter named '{fruitDespawnTrigger}'");

            anim.SetTrigger(fruitDespawnTrigger);

            // Try to find the exact clip named "collectorAnimator" and use its length
            var controller = anim.runtimeAnimatorController;
            float delay = despawnDelay;
            if (controller != null)
            {
                foreach (var clip in controller.animationClips)
                {
                    if (clip.name == "collectorAnimator")
                    {
                        delay = Mathf.Max(delay, clip.length);
                        break;
                    }
                }
            }

            Destroy(collision.gameObject, delay);
        }
        else
        {
            Destroy(collision.gameObject);
        }
    }

    private void UpdateText()
    {
        if (text != null)
        {
            // Guard against zero totalFruits to avoid "0/0" if desired — currently shows 0/0
            text.text = $"{points}/{totalFruits} fruits";
        }
    }

    // Shows a temporary message using the same UI text element, then restores the counter text.
    public void ShowTemporaryMessage(string message, float duration = 2f)
    {
        if (text == null)
        {
            Debug.Log(message);
            return;
        }

        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
            messageCoroutine = null;
        }

        messageCoroutine = StartCoroutine(ShowAndClear(message, duration));
    }

    private IEnumerator ShowAndClear(string message, float duration)
    {
        text.text = message;
        yield return new WaitForSeconds(duration);
        UpdateText();
        messageCoroutine = null;
    }
}
