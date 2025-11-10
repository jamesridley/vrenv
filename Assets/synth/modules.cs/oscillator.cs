// Example: Simple Oscillator Module
// Oscillator module
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
public class OscillatorModule : SynthModule
{
    public CableView Audio_Out;
    public XRSocketInteractor CV_In;

    [Header("Oscillator Settings")]
    public float baseFrequency = 0.0f;
    public float amplitude = 1f;
    
    private float phase = 0f;
    
    protected override void SetupJacks()
    {
        AddInput("CV");
        AddOutput("Audio");
        SetupInputGameObject(CV_In, "CV");
        SetupOutputGameObject(Audio_Out, "Audio");
    }

    public override void ProcessAudio(float deltaTime)
    {
        float cvInput = GetInput("CV", deltaTime);
        float actualFreq = baseFrequency * Mathf.Pow(2f, cvInput);
        // float actualFreq = cvInput > 0 ? cvInput : baseFrequency;

        // Generate sine wave
        float audioOut = Mathf.Sin(phase * 2f * Mathf.PI) * amplitude;
        outputValues["Audio"] = audioOut;

        // Advance phase
        phase += actualFreq / sampleRate;
        if (phase > 1f) phase -= 1f;
    }

    public void OnAmplitudeChanged(float newAmplitude)
    {
        // knob is 0-1 range
        amplitude = newAmplitude;
    }

    public void OnFrequencyChanged(float newFrequency)
    {
        // knob is 0-1 range
        baseFrequency = Mathf.Lerp(0f, 880f, newFrequency);
    }

    protected override string GetExtraDebugInfo()
    {
        return $"baseFrequency={baseFrequency:F2}\n amplitude={amplitude:F2}\n phase={phase:F2}";
    }
}