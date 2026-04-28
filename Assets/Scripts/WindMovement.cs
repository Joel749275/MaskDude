using UnityEngine;
using System.Collections;

public class WindMovement : MonoBehaviour
{
    [SerializeField] private float minInterval = 2f;
    [SerializeField] private float maxInterval = 6f;
    [SerializeField] private float driftDistance = 1f;
    [SerializeField] private float duration = 1f;

    private Vector3 basePos;

    void Start()
    {
        basePos = transform.position;
        StartCoroutine(WindLoop());
    }

    private IEnumerator WindLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));
            yield return PlayOnce();
        }
    }

    private IEnumerator PlayOnce()
    {
        Vector3 start = basePos + Vector3.right * (driftDistance * 0.5f);
        Vector3 end = basePos + Vector3.left * (driftDistance * 0.5f);
        float t = 0f;
        while (t < duration)
        {
            transform.position = Vector3.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = basePos;
    }

    public void Windanmi()
    {
        StartCoroutine(PlayOnce());
    }
}
