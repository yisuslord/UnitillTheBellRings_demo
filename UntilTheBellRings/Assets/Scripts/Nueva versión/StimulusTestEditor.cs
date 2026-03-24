using UnityEngine;

public class StimulusTestEditor : MonoBehaviour
{
    [SerializeField] private KeyCode teclaPrueba = KeyCode.Space;
    private StimulusEmitter emitter;

    void Awake() => emitter = GetComponent<StimulusEmitter>();

    void Update()
    {
        // Si presionas espacio en Play Mode, la vela "brilla" o el objeto "suena"
        if (Input.GetKeyDown(teclaPrueba))
        {
            emitter.Emit();
        }
    }
}