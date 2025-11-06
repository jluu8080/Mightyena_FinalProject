using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class AnimalAi : MonoBehaviour
{

    public enum AIState { Idle, Wonder }
    public AIState currentState;
    public NavMeshAgent agent;
    public Transform[] wonderPoints;
    private int wonderIndex = 0;
    private float idleTimer = 0f;

    void Start()
    {
        currentState = AIState.Idle;
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        switch (currentState)
        {
            case AIState.Idle:
                Idle();
                break;
            case AIState.Wonder:
                Wonder();
                break;
        }
    }

    void Idle()
    {
        agent.isStopped = true;
        idleTimer += Time.deltaTime;

        if (idleTimer >= 3f)
        {
            currentState = AIState.Wonder;
            idleTimer = 0f;
        }
    }

    void Wonder()
    {
        agent.isStopped = false;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            currentState = AIState.Idle;
            wonderIndex = (wonderIndex + 1) % wonderPoints.Length;
            agent.SetDestination(wonderPoints[wonderIndex].position);
        }

        if (!agent.hasPath)
        {
            agent.SetDestination(wonderPoints[wonderIndex].position);
        }
    }
}
