
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Settings Panel")]
    public GameObject imageVolume;
    public Slider volumeSlider;

    [Header("Gameplay Scene")]
    public string gameSceneName = "Scene";

    private void Start()
    {
        // Hide settings panel when menu opens
        if (imageVolume != null)
            imageVolume.SetActive(false);

        // Set slider to current volume
        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = AudioListener.volume;

            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    // START BUTTON
    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // SETTINGS BUTTON
    public void OpenSettings()
    {
        if (imageVolume != null)
            imageVolume.SetActive(true);
    }

    // BACK BUTTON
    public void CloseSettings()
    {
        if (imageVolume != null)
            imageVolume.SetActive(false);
    }

    // VOLUME SLIDER
    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }

    // QUIT BUTTON
    public void QuitGame()
    {
        Debug.Log("REMNANT - Game Closed");
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
    }
}