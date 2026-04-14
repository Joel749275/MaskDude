using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PLayerLife : MonoBehaviour
{
    [SerializeField] private AudioSource deathSound;

    [Header("Camera Shake")]
    [SerializeField] private float shakeDuration = 0.4f;
    [SerializeField] private float shakeMagnitude = 0.2f;

    private Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Die()
    {
        anim.SetTrigger("dead");
        rb.bodyType = RigidbodyType2D.Static;
        StartCoroutine(ShakeCamera());
    }

    // Anropas av Animation Event när dödsanimationen är klar
    void RestartLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (TransitionManager.Instance != null)
            TransitionManager.Instance.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }

    private IEnumerator ShakeCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) yield break;

        Vector3 originalPos = cam.transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = originalPos.x + Random.Range(-1f, 1f) * shakeMagnitude;
            float y = originalPos.y + Random.Range(-1f, 1f) * shakeMagnitude;
            cam.transform.position = new Vector3(x, y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        cam.transform.position = originalPos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            Die();
            deathSound.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Void"))
        {
            Die();
            deathSound.Play();
        }
    }
}