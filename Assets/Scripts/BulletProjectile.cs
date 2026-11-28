
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletProjectile : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 3f;

    private Rigidbody rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || other == null)
            return;

        // Ignore the player and all its child objects.
        if (other.transform.root.CompareTag("Player"))
            return;

        // Ignore the gun.
        if (other.GetComponentInParent<NeutraliserGun>() != null)
            return;

        // Only neutralise research subjects.
        ZombieChaseAI subject =
            other.GetComponentInParent<ZombieChaseAI>();

        if (subject != null)
        {
            if (subject.IsStopped())
                return;

            hasHit = true;

            subject.DisableSubject();

            NeutraliserGun gun =
                FindFirstObjectByType<NeutraliserGun>();

            if (gun != null)
                gun.SubjectNeutralised();

            Debug.Log("RESEARCH SUBJECT NEUTRALISED: " +
                      subject.gameObject.name);

            Destroy(subject.gameObject, 2f);
            Destroy(gameObject);
            return;
        }

        // Ignore unrelated trigger objects.
        if (other.isTrigger)
            return;

        // Ignore unrelated solid objects too.
        // They should not interfere with VR interaction.
    }
}
