using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SplashManager : MonoBehaviour
{
    [SerializeField] private Slider loadingBar;
    [SerializeField] private float minDuration = 3f;
    [SerializeField] private float maxDuration = 5f;

    void Start()
    {
        StartCoroutine(FakeLoad("MainMenu"));
    }


    IEnumerator FakeLoad(string nextSceneName)
    {
        float duration = Random.Range(minDuration, maxDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);

            // Optional: Add some curve or slight noise
            float easedProgress = Mathf.SmoothStep(loadingBar.value, progress, 0.1f);
            loadingBar.value = easedProgress;

            yield return null;
        }

        // Final ensure full bar
        loadingBar.value = 1f;
        yield return new WaitForSeconds(0.5f); // short wait
        SceneManager.LoadScene(nextSceneName);
    }

}
