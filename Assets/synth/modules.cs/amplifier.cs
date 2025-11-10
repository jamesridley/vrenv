using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
// Simple amplifier/VCA module
public class AmplifierModule : SynthModule
{
    public CableView Audio_Out;
    public XRSocketInteractor CV_In;
    public XRSocketInteractor Audio_In;

    [Header("Amplifier Settings")]
    public float baseGain = 1f;
    
    protected override void SetupJacks()
    {
        AddInput("AudioIn");
        AddInput("CV");
        AddOutput("Audio");
        SetupInputGameObject(Audio_In, "AudioIn");
        SetupInputGameObject(CV_In, "CV");
        SetupOutputGameObject(Audio_Out, "Audio");
    }

    public override void ProcessAudio(float deltaTime)
    {
        float audioInput = GetInput("AudioIn", deltaTime);
        float cvInput = GetInput("CV", deltaTime);
        if (!InputConnectionExists("CV"))
        {
            cvInput = 1f; // default to unity gain if no CV connected
        }

        float finalGain = baseGain * cvInput;
        outputValues["Audio"] = audioInput * finalGain;
    }

    public void OnBaseGainChanged(float newBaseGain)
    {
        // knob is 0-1 range mapped to 0 to 2
        baseGain = Mathf.Lerp(0f, 2f, newBaseGain);
    }

    protected override string GetExtraDebugInfo()
    {
        return $"baseGain={baseGain:F2}";
    }
}