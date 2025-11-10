// Output module (speakers)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
public class OutputModule : SynthModule
{
    public XRSocketInteractor Audio_In;
    [Header("Output Settings")]
    public float masterVolume = 0.5f;

    private float currentOutput = 0f;
    
    [Header("Visualization")]
    public bool enableVisualization = true;
    public int bufferSize = 1024;
    private float[] waveformBuffer;
    private int bufferIndex = 0;

     private AudioSource audioSource;
    private float deltaTimePerSample;

    private Dictionary<string, SynthModule> modules = new Dictionary<string, SynthModule>();
    

    protected override void SetupJacks()
    {
        AddInput("Audio");
        SetupInputGameObject(Audio_In, "Audio");
        // if (enableVisualization)
        waveformBuffer = new float[bufferSize];
    }

    public override void ProcessAudio(float deltaTime)
    {
        currentOutput = GetInput("Audio", deltaTime) * masterVolume;
    }

    public float GetFinalOutput(float deltaTime)
    {
        ProcessAudio(deltaTime);
        return currentOutput;
    }



    public float[] GetWaveformData()
    {
        return waveformBuffer;
    }

    
    protected override void Start()
    {
        base.Start();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            Debug.Log("AudioSource component added to ModularSynth GameObject: " + gameObject.name);
        }
        
        audioSource.playOnAwake = true;
        audioSource.loop = true;
        audioSource.Play();

        deltaTimePerSample = 1f / AudioSettings.outputSampleRate;

        
    }
    
    void OnAudioFilterRead(float[] data, int channels)
    {
        // if (mainOutput == null) return;

        // Clear the modules dictionary before collecting to avoid growing it every audio frame
        // when connections change. Collect populates 'modules' by adding entries; if we don't
        // clear it first, modules can accumulate references over time leading to memory growth.
        modules.Clear();
        Collect(modules);

        for (int i = 0; i < data.Length; i += channels)
        {
            foreach (var module in modules.Values)
            {
                module.ProcessAudio(deltaTimePerSample);
            }
            float sample = GetFinalOutput(deltaTimePerSample);

            for (int channel = 0; channel < channels; channel++)
            {
                data[i + channel] = sample;
            }
        }
    }
    
    // Utility functions for patching jacks
    public void PatchCable(SynthModule fromModule, string fromJack, SynthModule toModule, string toJack)
    {
        var outputJack = fromModule.GetOutputJack(fromJack);
        var inputJack = toModule.GetInputJack(toJack);
        
        if (outputJack != null && inputJack != null)
        {
            inputJack.ConnectTo(outputJack);
            Debug.Log($"Patched: {fromModule.name}.{fromJack} → {toModule.name}.{toJack}");
        }
        else
        {
            Debug.LogError($"Failed to patch: {fromModule.name}.{fromJack} → {toModule.name}.{toJack} (out={outputJack != null}, in={inputJack != null})");
        }
    }
    
    public void UnpatchCable(SynthModule fromModule, string fromJack, SynthModule toModule, string toJack)
    {
        var outputJack = fromModule.GetOutputJack(fromJack);
        var inputJack = toModule.GetInputJack(toJack);
        
        if (outputJack != null && inputJack != null)
        {
            inputJack.Disconnect(outputJack);
        }
    }

    protected override string GetExtraDebugInfo()
    {
        return $"masterVolume={masterVolume:F2}";
    }
}