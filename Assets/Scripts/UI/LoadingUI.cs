using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingUI : MonoBehaviour
{
    public static LoadingUI Instance;

    [Header("References")]
    public CanvasGroup canvasGroup;
    public Slider progressSlider;

    [Header("Settings")]
    public float fadeDuration = 0.25f;

    void Awake()
    {
        Instance = this;

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        progressSlider.value = 0f;
    }

    public void Show()
    {
        progressSlider.value = 0f;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.blocksRaycasts = false;
    }

    public void SetProgress(float value)
    {
        progressSlider.value = value;
    }

    public IEnumerator FadeOut()
    {
        float t = 0f;
        canvasGroup.blocksRaycasts = true;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    public IEnumerator FadeIn()
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }
}
