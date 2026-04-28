using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance { get; private set; }

    [Header("Prefab (required)")]
    [Tooltip("Drag your SpinTransition prefab here.")]
    [SerializeField] private GameObject transitionLayerPrefab;

    [SerializeField] private float transitionTime = 0.6f;

    private SpinTransitionLayer transitionLayer;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (transitionLayerPrefab != null)
        {
            var inst = Instantiate(transitionLayerPrefab);
            DontDestroyOnLoad(inst);
            inst.transform.SetParent(transform, false);
            transitionLayer = inst.GetComponentInChildren<SpinTransitionLayer>(true);
        }
        else
        {
            // No prefab assigned — proceed without transition layer.
        }

        if (transitionLayer != null)
            transitionLayer.HideImmediately();
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(DoTransition(sceneName));
    }

    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(DoTransition(sceneIndex.ToString(), true));
    }

    private IEnumerator DoTransition(string sceneName, bool useIndex = false)
    {
        if (transitionLayer == null)
        {
            LoadSceneDirect(sceneName, useIndex);
            yield break;
        }

        bool showDone = false;
        transitionLayer.SetCallback(() => { showDone = true; });
        transitionLayer.Show(transitionTime, 0f);

        yield return new WaitUntil(() => showDone);

        LoadSceneDirect(sceneName, useIndex);

        yield return null;

        transitionLayer.Hide(transitionTime, 0f);
    }

    private void LoadSceneDirect(string sceneName, bool useIndex)
    {
        if (useIndex)
            SceneManager.LoadScene(int.Parse(sceneName));
        else
            SceneManager.LoadScene(sceneName);
    }
}