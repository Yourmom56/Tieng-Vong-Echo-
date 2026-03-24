using UnityEngine;

public class DemoEndUI : MonoBehaviour
{
    public GameObject uiPanel;
    public float fadeDuration = 1f;

    private CanvasGroup canvasGroup;
    private bool isActive = false;

    void Start()
    {
        uiPanel.SetActive(false);

        // Get or add CanvasGroup automatically
        canvasGroup = uiPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = uiPanel.AddComponent<CanvasGroup>();
        }

        canvasGroup.alpha = 0f;
    }

    public void ShowEndScreen()
    {
        if (isActive) return;

        isActive = true;

        uiPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(FadeIn());
    }

    System.Collections.IEnumerator FadeIn()
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime; // works even when paused
            canvasGroup.alpha = t / fadeDuration;
            yield return null;
        }

        canvasGroup.alpha = 1f;

        // Freeze AFTER fade
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}