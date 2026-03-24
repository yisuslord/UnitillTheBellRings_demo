using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class SensibleEnemy : Enemy_Base, IStimulusReceiver
{
    private enum State { Wandering, Investigating, Chasing }
    [SerializeField] private State currentState = State.Wandering;

    [Header("Sensible Settings")]
    [SerializeField] private float investigationTime = 3f;
    private float stateTimer;
    private Vector2 lastStimulusPos;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Update()
    {
        UpdateState();
    }

    protected override void UpdateState()
    {
        switch (currentState)
        {
            case State.Wandering:
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                {
                    Wander();
                }
                break;

            case State.Investigating:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    currentState = State.Wandering;
                }
                break;
        }
    }

    private void Wander()
    {
        Vector2 randomPoint = (Vector2)transform.position + Random.insideUnitCircle * wanderRadius;
        MoveTo(randomPoint);
    }

    // Implementación de la Interfaz (Sin Tags)
    public void OnStimulusReceived(Vector2 position, StimulusType type, float intensity)
    {
        // Aquí podrías filtrar: si es Luz, reacciona más rápido, etc.
        lastStimulusPos = position;
        stateTimer = investigationTime;
        currentState = State.Investigating;

        MoveTo(lastStimulusPos);
        Debug.Log($"Sensible detectó {type} en {position}");
    }
}