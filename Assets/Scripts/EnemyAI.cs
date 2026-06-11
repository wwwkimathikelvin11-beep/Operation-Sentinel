using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 20f;
    public float attackRange = 10f;
    public float attackCooldown = 1f;
    public int damage = 10;

    private NavMeshAgent agent;
    private float nextAttack;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null) return;

        float distance =
            Vector3.Distance(transform.position,
            player.position);

        if (distance <= detectionRange)
        {
            agent.SetDestination(player.position);
        }

        if (distance <= attackRange)
        {
            agent.isStopped = true;

            if (Time.time >= nextAttack)
            {
                nextAttack =
                    Time.time + attackCooldown;

                Attack();
            }
        }
        else
        {
            agent.isStopped = false;
        }
    }

    void Attack()
    {
        PlayerHealth hp =
            player.GetComponent<PlayerHealth>();

        if (hp != null)
        {
            hp.TakeDamage(damage);
        }
    }
}
