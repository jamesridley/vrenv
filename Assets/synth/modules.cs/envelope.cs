using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
// Envelope generator triggered by gate signals
public class EnvelopeModule : SynthModule
{
    public CableView CV_Out;
    public XRSocketInteractor Gate_In;

    [Header("Envelope Settings")]
    public float attackTime = 0.05f;
    public float releaseTime = 0.5f;

    private float envelopeLevel = 0f;
    private bool wasGateOn = false;

    protected override void SetupJacks()
    {
        AddInput("Gate");
        AddOutput("CV");
    }

    public override void ProcessAudio(float deltaTime)
    {
        float gateSignal = GetInput("Gate", deltaTime);
        bool gateOn = gateSignal > 0.5f;
        // Debug.Log("Gate Signal: " + gateSignal + " Gate On: " + gateOn);
        if (gateOn)
        {
            // Attack phase
            envelopeLevel += deltaTime / attackTime;
            if (envelopeLevel > 1f) envelopeLevel = 1f;
        }
        else
        {
            // Release phase
            envelopeLevel -= deltaTime / releaseTime;
            if (envelopeLevel < 0f) envelopeLevel = 0f;
        }
        wasGateOn = gateOn;
        outputValues["CV"] = envelopeLevel;
    }

    public string GetState()
    {
        return $"Envelope Level: {envelopeLevel}, Gate On: {wasGateOn}";
    }

    public void OnAttackTimeChanged(float newAttackTime)
    {
        // knob is 0-1 range mapped to 0.01s to 2s
        attackTime = Mathf.Lerp(0.01f, 2f, newAttackTime);
    }
    public void OnReleaseTimeChanged(float newReleaseTime)
    {
        // knob is 0-1 range mapped to 0.01s to 5s
        releaseTime = Mathf.Lerp(0.01f, 5f, newReleaseTime);
    }

    protected override string GetExtraDebugInfo()
    {
        return $"attackTime={attackTime:F2}\n releaseTime={releaseTime:F2}\n envelopeLevel={envelopeLevel:F2}";
    }
}