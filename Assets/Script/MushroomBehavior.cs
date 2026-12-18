using UnityEngine;
using UnityEngine.AI;

public class MushroomBehavior : MonoBehaviour
{
    [Header("patrol point")]
    public Transform patrolPoint1;
    public Transform patrolPoint2;
    public Transform patrolPoint3;

    private Transform[] patorlPoints;
    private int patrolIndex;

    [Header("patrol")]
    public float patrolSpeed = 3f;
    public float idleDuration = 1f;
    private float idleTimer;

    private Transform player;
    private NavMeshAgent agent;
    private EnemyState currentState;

    private float chaseSpeed = 5f;

    private float detectRange = 8f;
    private float disengageDistence = 12f;

    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<FirstPersonController>().transform;
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        patrolIndex = 0;
        patorlPoints = new[]
        {
            patrolPoint1,
            patrolPoint2,
            patrolPoint3
        };

        EnterPatrol();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimtion();
        if (currentState != EnemyState.Chase && CanSeePlayer())
        {
            EnterChase();
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle();
                break;

            case EnemyState.Patrol:
                UpdatePatrol();
                break;

            case EnemyState.Chase:
                UpdateChase();
                break;
        }
    }

    void EnterIdle()
    {
        Debug.Log("enter idle");
        currentState = EnemyState.Idle;
        idleTimer = idleDuration;
        anim.SetFloat("Speed", 0f);
    }

    void UpdateIdle()
    {
        idleTimer -= Time.deltaTime;

        if (idleTimer <= 0f)
        {
            patrolIndex = (patrolIndex + 1) % patorlPoints.Length;

            EnterPatrol();
        }
    }

    void EnterPatrol()
    {
        currentState = EnemyState.Patrol;

        agent.speed = patrolSpeed;

        agent.SetDestination(patorlPoints[patrolIndex].position);
    }

    void UpdatePatrol()
    {
        if (agent.pathPending)
        {
            return;
        }

        // 是否还在路上
        if (agent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            return;
        }

        if (agent.remainingDistance <= agent.stoppingDistance + 0.5f)
        {
            EnterIdle();
        }
    }

    void EnterChase()
    {
        currentState = EnemyState.Chase;

        agent.speed = chaseSpeed;
    }

    void UpdateChase()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance >= disengageDistence)
        {
            EnterPatrol();
        }

        agent.SetDestination(player.position);
    }

    bool CanSeePlayer()
    {
        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= detectRange)
        {
            return true;
        }

        return false;
    }

    private void UpdateAnimtion()
    {
        float speed = agent.speed;

        anim.SetFloat("Speed", Mathf.Clamp01(speed), 0.1f, Time.deltaTime);
    }
}

public enum EnemyState
{
    Idle,
    Patrol,
    Chase
}