using System.Collections.Generic;
using UnityEngine;

// Main modular synth controller
public class ModularSynth : MonoBehaviour
{
    [Header("Synth Setup")]
    public OutputModule mainOutput;
    
    private AudioSource audioSource;
    private float deltaTimePerSample;

    private Dictionary<string, SynthModule> modules = new Dictionary<string, SynthModule>();
    
    void Start()
    {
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
        if (mainOutput == null) return;

        // Clear accumulated module list before collecting current graph. Without clearing,
        // the dictionary will only ever grow as new modules are discovered and never remove
        // entries for modules that were disconnected/created dynamically, which causes
        // memory growth over long sessions.
        modules.Clear();
        mainOutput.Collect(modules);

        for (int i = 0; i < data.Length; i += channels)
        {
            foreach (var module in modules.Values)
            {
                module.ProcessAudio(deltaTimePerSample);
            }
            float sample = mainOutput.GetFinalOutput(deltaTimePerSample);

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
}
  