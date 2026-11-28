
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class ZombieChaseAI : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform player;
    public AudioSource voiceSource;

    [Header("Player Detection")]
    public string playerTag = "Player";
    public float detectionDistance = 6f;
    public float attackDistance = 2.5f;

    [Header("Movement")]
    public float walkSpeed = 1.8f;
    public float crawlSpeed = 0.9f;
    public float rotationSpeed = 360f;
    public float gravity = 9.81f;

    [Header("Wandering")]
    public float wanderRadius = 8f;
    public float directionChangeMin = 3f;
    public float directionChangeMax = 5f;

    [Header("Crawling")]
    public bool allowCrawling = true;
    public float crawlIntervalMin = 6f;
    public float crawlIntervalMax = 12f;
    public float crawlDuration = 3f;

    [Header("Attack")]
    public float attackDuration = 1.2f;
    public float attackInterval = 2f;

    [Header("Player Damage")]
    public float damagePerAttack = 15f;
    private PlayerHealth playerHealth;

    [Header("Voice Effects")]
    public AudioClip[] growlClips;
    public AudioClip[] screamClips;
    public AudioClip[] breathingClips;
    public float voiceIntervalMin = 5f;
    public float voiceIntervalMax = 10f;

    private CharacterController controller;

    private bool isActive;
    private bool isCrawling;
    private bool isAttacking;

    private Vector3 wanderTarget;
    private Vector3 verticalVelocity;

    private float wanderTimer;
    private float crawlTimer;
    private float crawlEndTimer;
    private float attackCooldown;
    private float voiceTimer;
    private bool isStopped;
    private Coroutine attackCoroutine;
    private string currentState = "";

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (voiceSource == null)
            voiceSource = GetComponent<AudioSource>();

        if (voiceSource == null)
            voiceSource = gameObject.AddComponent<AudioSource>();

        voiceSource.playOnAwake = false;
        voiceSource.loop = false;
        voiceSource.spatialBlend = 1f;
        voiceSource.minDistance = 2f;
        voiceSource.maxDistance = 15f;

        SetAnimation(false, false, false);
    }

    public void StartWandering(Transform playerTarget)
    {
        Debug.Log("[Zombie AI] StartWandering called: " + name);

        player = playerTarget;

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag(playerTag);

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogError("[Zombie AI] Player not found: " + name);
            return;
        }

        playerHealth = player.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = player.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = player.GetComponentInChildren<PlayerHealth>();

        if (playerHealth == null)
            Debug.LogError("[Zombie AI] PlayerHealth not found on player rig!");

        isActive = true;
        isAttacking = false;
        isCrawling = false;

        attackCooldown = 0f;
        wanderTimer = 0f;

        crawlTimer = Random.Range(
            crawlIntervalMin, crawlIntervalMax);

        voiceTimer = Random.Range(
            voiceIntervalMin, voiceIntervalMax);

        ChooseWanderTarget();

        SetState("WANDERING");

        Debug.Log("[Zombie AI] ACTIVATED: " + name);
    }

    private void Update()
    {
        if (!isActive)
            return;

        if (player == null)
            return;

        if (playerHealth != null && playerHealth.IsDead())
        {
            StopAI();
            return;
        }

        UpdateGravity();

        attackCooldown = Mathf.Max(
            0f, attackCooldown - Time.deltaTime);

        UpdateVoiceTimer();

        float distance = GetPlayerDistance();

        if (distance <= attackDistance)
        {
            AttackPlayer();
        }
        else if (distance <= detectionDistance)
        {
            ChasePlayer();
        }
        else
        {
            Wander();
        }
    }

    private float GetPlayerDistance()
    {
        Vector3 a = transform.position;
        Vector3 b = player.position;

        a.y = 0f;
        b.y = 0f;

        return Vector3.Distance(a, b);
    }

    private void ChasePlayer()
    {
        if (isAttacking)
            return;

        isCrawling = false;

        SetState("CHASING");
        SetAnimation(true, false, false);

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            RotateTowards(direction);
            Move(direction.normalized, walkSpeed);
        }
    }

    private void AttackPlayer()
    {
        if (isAttacking)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            RotateTowards(direction);

            if (attackCooldown > 0f)
                Move(direction.normalized, walkSpeed * 0.5f);
        }

        if (attackCooldown <= 0f && attackCoroutine == null)
        {
            attackCoroutine = StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        isCrawling = false;

        SetState("ATTACKING");
        SetAnimation(false, false, true);

        Debug.Log("[Zombie AI] ATTACKING: " + name);

        // Damage is applied once per attack.
        if (playerHealth != null && !playerHealth.IsDead())
        {
            playerHealth.TakeDamage(damagePerAttack);

            Debug.Log("[Zombie AI] Player damaged by " +
                      name + " for " + damagePerAttack);
        }

        float timer = 0f;

        while (timer < attackDuration)
        {
            if (player != null)
            {
                Vector3 direction = player.position - transform.position;
                direction.y = 0f;

                if (direction.sqrMagnitude > 0.01f)
                    RotateTowards(direction);
            }

            ApplyVerticalMovement();

            timer += Time.deltaTime;
            yield return null;
        }

        isAttacking = false;
        attackCooldown = attackInterval;
        attackCoroutine = null;

        SetAnimation(false, false, false);
        SetState("ATTACK COOLDOWN");
    }

    private void Wander()
    {
        if (isAttacking)
            return;

        wanderTimer -= Time.deltaTime;
        crawlTimer -= Time.deltaTime;

        if (wanderTimer <= 0f)
            ChooseWanderTarget();

        if (allowCrawling && !isCrawling && crawlTimer <= 0f)
        {
            isCrawling = true;
            crawlEndTimer = crawlDuration;
            SetState("CRAWLING");
        }

        if (isCrawling)
        {
            crawlEndTimer -= Time.deltaTime;

            if (crawlEndTimer <= 0f)
            {
                isCrawling = false;

                crawlTimer = Random.Range(
                    crawlIntervalMin, crawlIntervalMax);

                SetState("WANDERING");
            }
        }

        Vector3 direction = wanderTarget - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 0.6f)
        {
            ChooseWanderTarget();

            direction = wanderTarget - transform.position;
            direction.y = 0f;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            RotateTowards(direction);

            float speed = isCrawling ? crawlSpeed : walkSpeed;

            Move(direction.normalized, speed);
        }

        SetAnimation(!isCrawling, isCrawling, false);
    }

    private void ChooseWanderTarget()
    {
        Vector2 randomPoint =
            Random.insideUnitCircle * wanderRadius;

        wanderTarget = transform.position +
                       new Vector3(randomPoint.x, 0f, randomPoint.y);

        wanderTimer = Random.Range(
            directionChangeMin, directionChangeMax);
    }

    private void Move(Vector3 direction, float speed)
    {
        if (!controller.enabled)
            return;

        Vector3 movement = direction * speed;
        movement.y = verticalVelocity.y;

        controller.Move(movement * Time.deltaTime);
    }

    private void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void UpdateGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;
        else
            verticalVelocity.y -= gravity * Time.deltaTime;
    }

    private void ApplyVerticalMovement()
    {
        if (controller.enabled)
        {
            controller.Move(
                Vector3.up * verticalVelocity.y * Time.deltaTime);
        }
    }

    private void UpdateVoiceTimer()
    {
        voiceTimer -= Time.deltaTime;

        if (voiceTimer > 0f)
            return;

        voiceTimer = Random.Range(
            voiceIntervalMin, voiceIntervalMax);

        if (voiceSource == null || voiceSource.isPlaying)
            return;

        AudioClip clip = GetRandomVoiceClip();

        if (clip != null)
            voiceSource.PlayOneShot(clip);
    }

    private AudioClip GetRandomVoiceClip()
    {
        AudioClip[] selectedClips;

        float choice = Random.value;

        if (choice < 0.4f)
            selectedClips = growlClips;
        else if (choice < 0.7f)
            selectedClips = breathingClips;
        else
            selectedClips = screamClips;

        if (selectedClips == null || selectedClips.Length == 0)
            return null;

        return selectedClips[
            Random.Range(0, selectedClips.Length)];
    }

    private void SetAnimation(
        bool walking, bool crawling, bool attacking)
    {
        if (animator == null)
            return;

        animator.SetBool("IsWalking", walking);
        animator.SetBool("IsCrawling", crawling);
        animator.SetBool("IsAttacking", attacking);
    }

    private void SetState(string newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log("[Zombie AI] " + name +
                  " STATE: " + newState);
    }

    public void StopAI()
    {
        isActive = false;
        isAttacking = false;
        isCrawling = false;

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        SetAnimation(false, false, false);
        SetState("STOPPED");
    }

    private void OnDisable()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }
    public bool IsStopped()
{
    return isStopped;
}

public void DisableSubject()
{
    if (isStopped) return;

    isStopped = true;
    isActive = false;
    isAttacking = false;
    isCrawling = false;

    if (attackCoroutine != null)
    {
        StopCoroutine(attackCoroutine);
        attackCoroutine = null;
    }

    SetAnimation(false, false, false);

    Debug.Log("TEST SUBJECT NEUTRALISED: " + gameObject.name);
}
}
