using UnityEngine;

public class StimulusEmitter : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private StimulusType type;
    [SerializeField] private float radius = 5f;
    [SerializeField] private LayerMask enemyLayer;

    // Método para disparar el estímulo manualmente (ej. al encender una vela)

    [ContextMenu("Llamar Emitir Estímulo")] // <--- Añade esto
    public void Emit()
    {
        // Buscamos colisionadores en el área y en la capa de enemigos
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);

        foreach (var hit in hitEnemies)
        {
            // Intentamos obtener la interfaz (sin importar qué tipo de enemigo sea)
            if (hit.TryGetComponent(out IStimulusReceiver receiver))
            {
                receiver.OnStimulusReceived(transform.position, type, radius);
            }
        }
        Debug.Log("Estímulo emitido manualmente");
    }

    // Para visualizar el rango en el editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = type == StimulusType.Light ? Color.yellow : Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
