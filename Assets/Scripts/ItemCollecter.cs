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
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            bool hasTrigger = false;
            foreach (var p in anim.parameters)
            {
                if (p.type == AnimatorControllerParameterType.Trigger && p.name == fruitDespawnTrigger) { hasTrigger = true; break; }
            }

            anim.SetTrigger(fruitDespawnTrigger);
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
            text.text = $"{points}/{totalFruits} fruits";
        }
    }

    public void ShowTemporaryMessage(string message, float duration = 2f)
    {
        if (text == null)
        {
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
