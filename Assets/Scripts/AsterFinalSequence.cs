
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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

    [Header("ASTER Model")]
    public Animator asterAnimator;

    [Header("Shutdown Effects")]
    public GameObject[] controllerLights;
    public GameObject controllerCore;

    [Header("Scene Transition")]
    public string nextSceneName = "WakeupScene";

    private Coroutine dialogueRoutine;
    private bool isShutdown;

    public void StartFinalDialogue()
    {
        if (isShutdown || dialogueRoutine != null)
            return;

        if (asterAnimator != null)
            asterAnimator.enabled = true;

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

        // Stop remaining dialogue
        if (dialogueRoutine != null)
        {
            StopCoroutine(dialogueRoutine);
            dialogueRoutine = null;
        }

        // Hide dialogue and stop voice
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.HideDialogue();

        // Stop ASTER animation
        if (asterAnimator != null)
            asterAnimator.enabled = false;

        // Turn off controller lights
        foreach (GameObject lightObject in controllerLights)
        {
            if (lightObject != null)
                lightObject.SetActive(false);
        }

        // Turn off controller core
        if (controllerCore != null)
            controllerCore.SetActive(false);

        Debug.Log("ASTER CORE OFFLINE!");

        // Immediately load next scene
        SceneManager.LoadScene(nextSceneName);
    }
}
