using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class Enemy_Base : MonoBehaviour
{
    protected NavMeshAgent agent;

    [Header("Base Settings")]
    [SerializeField] protected float wanderRadius = 5f;
    [SerializeField] protected float speed = 3.5f;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        // Importante para Top-Down 2D
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = speed;
    }

    protected abstract void UpdateState();

    // Método útil para que todos los enemigos puedan moverse a un punto
    public void MoveTo(Vector2 destination)
    {
        if (agent.isActiveAndEnabled)
            agent.SetDestination(destination);
    }
}