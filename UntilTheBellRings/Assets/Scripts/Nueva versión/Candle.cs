using UnityEngine;

public class Candle : MonoBehaviour
{
    private StimulusEmitter emitter;
    public bool isLit = false;

    private void Awake() => emitter = GetComponent<StimulusEmitter>();

    public void LightCandle()
    {
        isLit = true;
        // Al encenderse, enviamos el estímulo inmediatamente
        emitter.Emit();

        // Opcional: Si queremos que sigan viniendo mientras brille
        InvokeRepeating(nameof(EmitContinuousStimulus), 2f, 2f);
    }

    private void EmitContinuousStimulus()
    {
        if (isLit) emitter.Emit();
    }
}