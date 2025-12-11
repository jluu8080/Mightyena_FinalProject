using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class AnimalAi : MonoBehaviour
{
    public enum AIState { Idle, Patrol}
    public AIState currentState;
    public NavMeshAgent agent;
    public Transform[] patrolPoints;
    private int patrolIndex = 0;
    private float idleTimer = 0f;

    void Start()
    {
        currentState = AIState.Idle;
        agent = GetComponentInParent<NavMeshAgent>();
        // Just in case
        if (agent == null)
        {
            Debug.LogError("AnimalAI: No NavMeshAgent found on parent of " + gameObject.name);
        }
    }

    void Update()
    {
        switch (currentState)
        {
            case AIState.Idle:
                Idle();
                break;
            case AIState.Patrol:
                Patrol();
                break;
        }
    }

    void Idle()
    {
        agent.isStopped = true;
        idleTimer += Time.deltaTime;

        if (idleTimer >= 3f)
        {
            currentState = AIState.Patrol;
            idleTimer = 0f;
        }
    }

    void Patrol()
    {
        agent.isStopped = false;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            currentState = AIState.Idle;
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }

        if (!agent.hasPath)
        {
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }
}