
using UnityEngine;

public class RooftopDialogueTrigger : MonoBehaviour
{
    public AsterFinalSequence asterSequence;

    private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player"))
        {
            hasTriggered = true;

            if (asterSequence != null)
            {
                asterSequence.StartFinalDialogue();
            }

            Debug.Log("PLAYER ENTERED ROOFTOP - ASTER FINAL DIALOGUE STARTED");
        }
    }
}
