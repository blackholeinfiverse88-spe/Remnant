
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

[System.Serializable]
public class AsterDialogueLine
{
    [TextArea(2, 4)]
    public string dialogue;

    public AudioClip voiceClip;

    public float displayTime = 4f;
}

public class AsterFinalSequence : MonoBehaviour
{
    [Header("ASTER Dialogue")]
    public AsterDialogueLine[] dialogueLines;

    [Header("Shutdown Effects")]
    public GameObject[] controllerLights;
    public GameObject controllerCore;

    [Header("Screen Fade")]
    public Image fadeImage;
    public float fadeDuration = 3f;

    [Header("Scene Transition")]
    public string nextSceneName = "WakeupScene";
    public float blackScreenWait = 2f;

    private Coroutine dialogueRoutine;
    private bool isShutdown;

    public void StartFinalDialogue()
    {
        if (isShutdown || dialogueRoutine != null)
            return;

        dialogueRoutine = StartCoroutine(PlayFinalDialogue());
    }

    private IEnumerator PlayFinalDialogue()
    {
        foreach (AsterDialogueLine line in dialogueLines)
        {
            if (isShutdown)
                yield break;

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogue(
                    line.dialogue,
                    line.voiceClip,
                    line.displayTime
                );
            }

            float waitTime = line.displayTime;

            if (line.voiceClip != null)
                waitTime = Mathf.Max(waitTime, line.voiceClip.length);

            yield return new WaitForSeconds(waitTime + 0.3f);
        }

        dialogueRoutine = null;
    }

    public void ShutdownAster()
    {
        if (isShutdown)
            return;

        isShutdown = true;

        if (dialogueRoutine != null)
        {
            StopCoroutine(dialogueRoutine);
            dialogueRoutine = null;
        }

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.HideDialogue();

        StartCoroutine(ShutdownSequence());
    }

    private IEnumerator ShutdownSequence()
    {
        // Turn off controller lights
        foreach (GameObject lightObject in controllerLights)
        {
            if (lightObject != null)
                lightObject.SetActive(false);
        }

        // Turn off central core
        if (controllerCore != null)
            controllerCore.SetActive(false);

        Debug.Log("ASTER CORE OFFLINE!");

        // Fade screen to black
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);

            Color color = fadeImage.color;
            color.a = 0f;
            fadeImage.color = color;

            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                color.a = Mathf.Clamp01(elapsed / fadeDuration);
                fadeImage.color = color;

                yield return null;
            }

            color.a = 1f;
            fadeImage.color = color;
        }

        yield return new WaitForSecondsRealtime(blackScreenWait);

        SceneManager.LoadScene(nextSceneName);
    }
}
