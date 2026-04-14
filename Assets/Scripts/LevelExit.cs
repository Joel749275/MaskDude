using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextSceneName;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var collector = FindObjectOfType<ItemCollecter>();
            if (collector != null)
            {
                if (collector.Collected < collector.TotalFruits)
                {
                    collector.ShowTemporaryMessage($"Level exit blocked: collected {collector.Collected}/{collector.TotalFruits} fruits.");
                    return;
                }
            }

            // Use TransitionManager when available so the spin transition runs.
            if (TransitionManager.Instance != null)
            {
                TransitionManager.Instance.LoadScene(nextSceneName);
            }
            else
            {
                // Fallback if TransitionManager hasn't been created
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}
