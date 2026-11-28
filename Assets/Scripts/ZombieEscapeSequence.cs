
using UnityEngine;
using System.Collections;

public class ZombieEscapeSequence : MonoBehaviour
{
    [Header("Test Subjects")]
    public ZombieChaseAI[] testSubjects;

    [Header("Player")]
    public Transform player;

    [Header("Sequence Settings")]
    public float escapeDelay = 1.5f;

    [Header("Alarm Audio")]
    public AudioSource audioSource;
    public AudioClip alarmClip;

    [Range(0f, 1f)]
    public float alarmVolume = 1f;

    private bool sequenceStarted;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = alarmVolume;
        audioSource.mute = false;
    }

    public void StartEscapeSequence()
    {
        if (sequenceStarted)
            return;

        if (testSubjects == null || testSubjects.Length == 0)
        {
            Debug.LogError("NO TEST SUBJECTS ASSIGNED!");
            return;
        }

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogError("PLAYER NOT FOUND!");
            return;
        }

        sequenceStarted = true;

        Debug.Log("CONTAINMENT BREACH STARTED!");

        if (alarmClip != null)
        {
            audioSource.PlayOneShot(alarmClip, alarmVolume);
            Debug.Log("PLAYING CONTAINMENT ALARM!");
        }
        else
        {
            Debug.LogWarning("ALARM CLIP NOT ASSIGNED!");
        }

        StartCoroutine(ReleaseSubjects());
    }

    private IEnumerator ReleaseSubjects()
    {
        yield return new WaitForSeconds(escapeDelay);

        Debug.Log("TEST SUBJECTS ESCAPING!");

        foreach (ZombieChaseAI subject in testSubjects)
        {
            if (subject != null)
                subject.StartWandering(player);
        }

        Debug.Log("ALL TEST SUBJECTS RELEASED!");
    }
}
