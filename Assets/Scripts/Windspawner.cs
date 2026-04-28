using UnityEngine;
using System.Collections;

public class WindSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject windPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnY = -2.41f;
    [SerializeField] private float spawnXMin = -8.9f;
    [SerializeField] private float spawnXMax = 8.9f;
    [SerializeField] private float minInterval = 2f;
    [SerializeField] private float maxInterval = 6f;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));
            SpawnWind();
        }
    }

    private void SpawnWind()
    {
        float x = Random.Range(spawnXMin, spawnXMax);
        Vector3 pos = new Vector3(x, spawnY, 0f);
        Instantiate(windPrefab, pos, Quaternion.identity);
    }
}