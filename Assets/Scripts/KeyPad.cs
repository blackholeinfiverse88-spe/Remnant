
using UnityEngine;
using TMPro;
using System.Collections;

public class FinalKeypad : MonoBehaviour
{
    [Header("Password")]
    public string correctPassword = "1234";

    [Header("Clue Requirement")]
    public ReadableClue requiredClue;

    [Header("UI")]
    public TMP_Text passwordDisplay;

    [Header("Ceiling and Stairs")]
    public Transform ceiling;
    public Vector3 ceilingOpenPosition;
    public GameObject stairsObject;

    public float animationSpeed = 1.5f;

    [Header("Audio")]
    public AudioSource mechanismAudio;

    private string enteredPassword = "";
    private bool unlocked = false;
    private bool isAnimating = false;

    private Vector3 ceilingClosedPosition;

    private void Start()
    {
        if (ceiling != null)
            ceilingClosedPosition = ceiling.position;

        // Keep stairs hidden until the keypad is unlocked.
        if (stairsObject != null)
            stairsObject.SetActive(false);
    }

    public void PressNumber(string number)
    {
        if (unlocked || isAnimating)
            return;

        if (!ClueHasBeenRead())
            return;

        if (enteredPassword.Length >= correctPassword.Length)
            return;

        enteredPassword += number;
        UpdateDisplay();
    }

    public void EnterPassword()
    {
        if (unlocked || isAnimating)
            return;

        if (!ClueHasBeenRead())
            return;

        if (enteredPassword == correctPassword)
        {
            unlocked = true;

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogue(
                    "ASTER: Unauthorized access detected. How did you find that?",
                    null, 4f
                );
            }

            Debug.Log("FINAL PASSWORD CORRECT!");

            StartCoroutine(OpenHiddenEntrance());
        }
        else
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogue(
                    "ACCESS DENIED. INCORRECT PASSWORD.",
                    null, 3f
                );
            }

            enteredPassword = "";
            UpdateDisplay();
        }
    }

    private bool ClueHasBeenRead()
    {
        if (requiredClue == null || !requiredClue.hasBeenRead)
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogue(
                    "ASTER: Find and read the clue before entering the password.",
                    null, 3f
                );
            }

            return false;
        }

        return true;
    }

    public void ClearPassword()
    {
        if (unlocked || isAnimating)
            return;

        enteredPassword = "";
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (passwordDisplay != null)
            passwordDisplay.text =
                new string('*', enteredPassword.Length);
    }

    private IEnumerator OpenHiddenEntrance()
    {
        isAnimating = true;

        if (mechanismAudio != null)
            mechanismAudio.Play();

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.PlayDialogue(
                "MECHANICAL ACCESS ACTIVATED. STAND CLEAR.",
                null, 3f
            );
        }

        // Open ceiling.
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed * animationSpeed);

            if (ceiling != null)
            {
                ceiling.position = Vector3.Lerp(
                    ceilingClosedPosition,
                    ceilingOpenPosition,
                    t
                );
            }

            yield return null;
        }

        if (ceiling != null)
            ceiling.position = ceilingOpenPosition;

        yield return new WaitForSeconds(0.5f);

        // Activate stairs without moving them.
        if (stairsObject != null)
        {
            stairsObject.SetActive(true);
            Debug.Log("HIDDEN STAIRS ACTIVATED!");
        }

        isAnimating = false;

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.PlayDialogue(
                "ASTER: The upper access is open. You should not go any further.",
                null, 4f
            );
        }

        Debug.Log("HIDDEN ENTRANCE OPENED!");
    }
}
