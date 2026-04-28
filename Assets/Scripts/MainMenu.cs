using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Level1";
    public GameObject optionsPanel;
    public Slider volumeSlider;

    [Header("Music")]
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private float fadeDuration = 1f;

    private const string VolumeKey = "MasterVolume";

    void Start()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        float saved = PlayerPrefs.GetFloat(VolumeKey, 1f);
        AudioListener.volume = saved;
        if (volumeSlider != null)
        {
            volumeSlider.value = saved;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
    }

    public void PlayGame()
    {
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        // Fada ut musiken
        if (backgroundMusic != null)
        {
            float startVolume = backgroundMusic.volume;
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                backgroundMusic.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
                yield return null;
            }
            backgroundMusic.Stop();
        }

        // Byt scen med transition
        if (TransitionManager.Instance != null)
            TransitionManager.Instance.LoadScene(gameSceneName);
        else
            SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OpenOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        PlayerPrefs.Save();
    }
}