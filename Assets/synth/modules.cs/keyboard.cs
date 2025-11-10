using UnityEngine;

public class KeyboardModule : SynthModule
{
    public CableView CV_Out;
    public CableView Gate_Out;
    private float currentCV = 0.0f;

    [SerializeField]
    private bool currentGate = false;
    
    protected override void SetupJacks()
    {
        AddOutput("CV");
        AddOutput("Gate");
        SetupOutputGameObject(CV_Out, "CV");
        SetupOutputGameObject(Gate_Out, "Gate");
    }
    
    public override void ProcessAudio(float deltaTime)
    {
        outputValues["CV"] = currentCV;
        outputValues["Gate"] = currentGate ? 1f : 0f;
    }
    
    public void TriggerNote(float frequency)
    {
        // Reference: C4 (Middle C) = 261.63Hz = 0V
        const float REFERENCE_FREQ = 261.63f;
        const float REFERENCE_CV = 0f;
        
        // Convert frequency to CV using 1V/octave standard
        // CV = log2(freq / refFreq) gives octaves from reference
        currentCV = Mathf.Log(frequency / REFERENCE_FREQ, 2f) + REFERENCE_CV;
        
        currentGate = true;
    }

    public void ReleaseNote()
    {
        currentGate = false;
    }
    
    protected override string GetExtraDebugInfo()
    {
        return $"currentCV={currentCV:F2}\n currentGate={currentGate}";
    }
}