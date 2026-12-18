using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Collections;

public class Dream : MonoBehaviour
{
    [Header("References")]
    public Volume globalVolume;
    public Image blackScreen;

    [Header("Settings")]
    public float blurDuration = 4f;
    public float fadeDuration = 2f;

    [Header("Scene")]
    public string dreamSceneName = "DreamScene";

    private DepthOfField depthOfField;
    private bool transitioning;

    public Dream dream;

    void Start()
    {
        if (globalVolume.profile.TryGet(out depthOfField))
        {
            depthOfField.active = true;
            depthOfField.mode.value = DepthOfFieldMode.Gaussian;

            depthOfField.gaussianStart.value = 0.1f;
            depthOfField.gaussianEnd.value = 0.2f;
            depthOfField.gaussianMaxRadius.value = 0f;
        }

        SetBlackAlpha(0f);
    }

    public void StartDreamTransition()
    {
        if (!transitioning)
            StartCoroutine(Transition());
    }

    IEnumerator Transition()
    {
        transitioning = true;

        float elapsed = 0f;

        while (elapsed < blurDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / blurDuration);

            if (depthOfField != null)
                depthOfField.gaussianMaxRadius.value =
                    Mathf.Lerp(0f, 1f, progress);

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            SetBlackAlpha(progress);

            yield return null;
        }

        SetBlackAlpha(1f);

        SceneManager.LoadScene(dreamSceneName);
    }

    void SetBlackAlpha(float alpha)
    {
        Color color = blackScreen.color;
        color.a = alpha;
        blackScreen.color = color;
    }
}
