
using UnityEngine;
using UnityEngine.InputSystem;

public class NeutraliserGun : MonoBehaviour
{
    [Header("Shooting")]
    public InputActionProperty shootAction;
    public GameObject bulletPrefab;
    public Transform shotPoint;
    public float bulletSpeed = 20f;
    public float shootCooldown = 0.5f;

    [Header("Subject Tracking")]
    public int totalSubjects = 4;

    [Header("Gun Switching")]
    public GameObject displayGun;

    private int neutralisedCount = 0;
    private float nextShootTime;
    private bool allSubjectsNeutralised;

   private void OnEnable()
{
    if (shootAction.action == null)
    {
        Debug.LogError("SHOOT ACTION IS NOT ASSIGNED!");
        return;
    }

    shootAction.action.Enable();

    Debug.Log("SHOOT ACTION ENABLED: " + shootAction.action.name);
}

private void OnDisable()
{
    if (shootAction.action != null)
        shootAction.action.Disable();
}

private void Update()
{
    if (allSubjectsNeutralised)
        return;

    if (shootAction.action == null)
        return;

    if (!shootAction.action.enabled)
        shootAction.action.Enable();

    if (shootAction.action.IsPressed())
    {
        if (Time.time >= nextShootTime)
        {
            Debug.Log("TRIGGER HELD - SHOOTING");
            Shoot();
        }
    }
}

    public void Shoot()
{
    Debug.Log("SHOOT METHOD CALLED");

    if (allSubjectsNeutralised)
    {
        Debug.Log("All subjects already neutralised!");
        return;
    }

    if (Time.time < nextShootTime)
    {
        Debug.Log("SHOOT COOLDOWN ACTIVE!");
        return;
    }

    if (bulletPrefab == null || shotPoint == null)
    {
        Debug.LogError("Bullet Prefab or Shot Point missing!");
        return;
    }

    nextShootTime = Time.time + shootCooldown;

    GameObject bullet = Instantiate(
        bulletPrefab,
        shotPoint.position,
        shotPoint.rotation
    );

    BulletProjectile projectile =
        bullet.GetComponent<BulletProjectile>();

    if (projectile != null)
        projectile.speed = bulletSpeed;

    Debug.Log("BULLET SPAWNED SUCCESSFULLY!");
}

    public void SubjectNeutralised()
    {
        if (allSubjectsNeutralised)
            return;

        neutralisedCount++;

        neutralisedCount = Mathf.Clamp(
            neutralisedCount, 0, totalSubjects
        );

        Debug.Log(
            "Subjects neutralised: " +
            neutralisedCount + " / " + totalSubjects
        );

        if (neutralisedCount < totalSubjects)
        {
            string message =
                "ASTER: RESEARCH SUBJECT 0" +
                neutralisedCount +
                " NEUTRALISED.\n" +
                neutralisedCount + " / " +
                totalSubjects +
                " subjects secured.";

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogue(
                    message, null, 3.5f
                );
            }
            else
            {
                Debug.LogError("DialogueManager instance not found!");
            }
        }
        else
        {
            allSubjectsNeutralised = true;

            string finalMessage =
                "ASTER: ALL RESEARCH SUBJECTS ARE SAFE.\n" +
                "Containment has been restored.";

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogue(
                    finalMessage, null, 5f
                );
            }

            Debug.Log("ALL RESEARCH SUBJECTS ARE SAFE!");

            if (displayGun != null)
                displayGun.SetActive(false);

            // Hide the held gun after all subjects are secured.
            gameObject.SetActive(false);
        }
    }
}
