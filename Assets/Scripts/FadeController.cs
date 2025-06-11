using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEditor.Rendering;

public class FadeController : MonoBehaviour
{
    public Image fadeImage; // Assign FadePanel Image in Inspector
    public float fadeDuration = 1.0f;

  

    public void FadeOut(System.Action onFadeComplete = null)
    {
        StartCoroutine(FadeOutRoutine(1f, 0f, onFadeComplete));
    }

    public void FadeIn(System.Action onFadeComplete = null)
    {
        StartCoroutine(FadeInRoutine(0f, 1f, onFadeComplete));
    }

    private IEnumerator FadeOutRoutine(float fromAlpha, float toAlpha, System.Action onFadeComplete)
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, timer / fadeDuration);
            fadeImage.color = new Color(color.r, color.g, color.b, alpha);
            timer += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = new Color(color.r, color.g, color.b, toAlpha);

        onFadeComplete?.Invoke();
    }

    private IEnumerator FadeInRoutine(float fromAlpha, float toAlpha, System.Action onFadeComplete)
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, timer / fadeDuration);
            fadeImage.color = new Color(color.r, color.g, color.b, alpha);
            timer += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = new Color(color.r, color.g, color.b, toAlpha);

        onFadeComplete?.Invoke();
    }
}
