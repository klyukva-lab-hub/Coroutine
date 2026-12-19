using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private bool fadeInOnStart = false;

    private CanvasGroup canvasGroup;
    private bool isLoading;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        if (fadeInOnStart)
        {
            canvasGroup.alpha = 1f;
            StartCoroutine(Fade(1f, 0f));
        }
        else
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }  
    }
    public void LoadScene(string sceneName)
    {
        if (isLoading) return;
        StartCoroutine(FadeAndLoad(sceneName));
    }
    private IEnumerator FadeAndLoad(string sceneName)
    {
        isLoading = true;
        yield return Fade(0f, 1f);
        SceneManager.LoadScene(sceneName);
    }
    private IEnumerator Fade(float from, float to)
    {
        canvasGroup.blocksRaycasts = true;
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = to;
        canvasGroup.blocksRaycasts = to > 0.5f;
    }
}
