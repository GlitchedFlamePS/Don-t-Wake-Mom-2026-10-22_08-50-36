using UnityEngine;

public class MinorEnemy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerVariables player;
    [SerializeField] AudioSource hitSound;

    [Header("Patrol")]
    [SerializeField] float patrolRadius = 3f;   // how far from its start point it wanders
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float waitTime = 1f;

    [Header("Attack")]
    [SerializeField] float damage = 10f;
    [SerializeField] float attackRadius = 0.8f;
    [SerializeField] float attackCooldown = 1.5f;

    Vector3 home, target;
    float waitTimer, cooldownTimer;
    Transform head;
    PlayerPowerUps powerUps;

    void Start()
    {
        home = transform.position;
        if (player == null) player = FindAnyObjectByType<PlayerVariables>();
        if (player != null) player.TryGetComponent(out powerUps);
        head = Camera.main != null ? Camera.main.transform : null;
        PickNewTarget();
    }

    void Update()
    {
        if (powerUps != null && powerUps.EnemiesFrozen) return;   // time freeze
        Patrol();
        TryAttack();
    }

    void Patrol()
    {
        if (waitTimer > 0f) { waitTimer -= Time.deltaTime; return; }

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir);
        else
        {
            waitTimer = waitTime;
            PickNewTarget();
        }
    }

    void PickNewTarget()
    {
        Vector2 r = Random.insideUnitCircle * patrolRadius;
        target = new Vector3(home.x + r.x, transform.position.y, home.z + r.y);
    }

    void TryAttack()
    {
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer > 0f || player == null || head == null) return;

        Vector3 a = transform.position, b = head.position;
        a.y = b.y = 0f;                                    // floor distance only
        if (Vector3.Distance(a, b) <= attackRadius)
        {
            if (player.TakeDamage(damage) && hitSound != null) hitSound.Play();
            cooldownTimer = attackCooldown;               // small pause after 1 attack
        }
    }
}
