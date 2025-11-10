using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;


public class SimpleNotePlayer : MonoBehaviour
{
        

    [Header("Note Settings")]
    // public float[] noteFrequencies = {
    //     261.63f,  // C4 (A key)
    //     293.66f,  // D4 (S key) 
    //     329.63f,  // E4 (D key)
    //     349.23f,   // F4 (F key)
    //     391.99f,
    //     440.00f,
    //     493.88f
    // };
    //dict:
    private Dictionary<string, float> noteFrequencies = new Dictionary<string, float>
    {
        { "C", 261.63f },  // C4
        { "D", 293.66f },  // D4
        { "E", 329.63f },  // E4
        { "F", 349.23f },  // F4
        { "G", 391.99f },  // G4
        { "A", 440.00f },  // A4
        { "B", 493.88f }   // B4
    };

    private GameObject currentlySelectedKey = null;
    private float currentFrequency = 0f;

    // Synth modules
    private KeyboardModule keyboard;
    
    
    void Start()
    {
        // SetupSynth();
        keyboard = GetComponent<KeyboardModule>();
    }
    
    void SetupSynth()
    {
        // Get or create modular synth
        // if (modularSynth == null)
        // {
        //     modularSynth = GetComponent<ModularSynth>();
        //     if (modularSynth == null)
        //     {
        //         modularSynth = gameObject.AddComponent<ModularSynth>();
        //     }
        // }
        
        // // Create modules
        // CreateModule(ref keyboard, "Keyboard");
        // CreateModule(ref oscillator, "Oscillator");
        // CreateModule(ref envelope, "Envelope");
        // CreateModule(ref amplifier, "Amplifier");
        // CreateModule(ref mainOutput, "MainOutput");
        
        // // Set up main output
        // mainOutput.masterVolume = 0.3f;
        // modularSynth.mainOutput = mainOutput;
        
        // // Patch cables (like real modular synth)
        // PatchSynth();
    }

    void CreateModule<T>(ref T module, string name) where T : SynthModule
    {
        GameObject moduleGO = new GameObject(name);
        moduleGO.transform.SetParent(transform);
        module = moduleGO.AddComponent<T>();
        

        module.GetComponent<SynthModule>().SetupJacksNow();
    }
    
    void PatchSynth()
    {
        // // Patch the synth like a real modular synthesizer
        // // Keyboard CV → Oscillator CV input
        // modularSynth.PatchCable(keyboard, "CV", oscillator, "CV");
        
        // // Keyboard Gate → Envelope Gate input
        // modularSynth.PatchCable(keyboard, "Gate", envelope, "Gate");
        
        // // Oscillator Audio → Amplifier Audio input
        // modularSynth.PatchCable(oscillator, "Audio", amplifier, "Audio");
        
        // // Envelope CV → Amplifier CV input (volume control)
        // modularSynth.PatchCable(envelope, "CV", amplifier, "CV");
        
        // // Amplifier Audio → Output Audio input
        // modularSynth.PatchCable(amplifier, "Audio", mainOutput, "Audio");
    }

    void Update()
    {
        // Handle keyboard input
        bool anyPressed = false;

        if (Keyboard.current[Key.A].isPressed)
        {
            keyboard.TriggerNote(noteFrequencies["C"]);
            anyPressed = true;
        }
        else if (Keyboard.current[Key.S].isPressed)
        {
            keyboard.TriggerNote(noteFrequencies["D"]);
            anyPressed = true;
        }
        else if (Keyboard.current[Key.D].isPressed)
        {
            keyboard.TriggerNote(noteFrequencies["E"]);
            anyPressed = true;
        }
        else if (Keyboard.current[Key.F].isPressed)
        {
            keyboard.TriggerNote(noteFrequencies["F"]);
            anyPressed = true;
        }

        if (!anyPressed)
        {
            keyboard.ReleaseNote();
        }
        else
        {

        }

         // Handle VR piano keys
        if (currentlySelectedKey != null)
        {
            keyboard.TriggerNote(currentFrequency);
        }
        else if (!anyPressed)
        {
            keyboard.ReleaseNote();
        }
    }
    
    public void OnPianoKeyPress(GameObject key)
    {
        if (noteFrequencies.ContainsKey(key.name))
        {
            currentlySelectedKey = key;
            currentFrequency = noteFrequencies[key.name];
        }
    }
    
    public void OnPianoKeyRelease(GameObject key)
    {
        if (currentlySelectedKey == key)
        {
            currentlySelectedKey = null;
            currentFrequency = 0f;
        }
    }
    
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 500));
        // GUILayout.Label("Modular Synth - Press A, S, D, F keys");
        // GUILayout.Label("A = C, S = D, D = E, F = F");
        GUILayout.Space(10);
        
        if (keyboard != null)
        {
            GUILayout.Label($"Keyboard CV: {keyboard.GetOutput("CV", 0):F1} Hz");
            GUILayout.Label($"Keyboard Gate: {keyboard.GetOutput("Gate", 0)}");
        }
        // if (envelope != null)
        // {
        //     GUILayout.Label($"Envelope Level: {envelope.GetOutput("CV", 0):F2}");
        // }
        // if (oscillator != null)
        // {
        //     GUILayout.Label($"Oscillator Audio: {oscillator.GetOutput("Audio", 0):F2}");
        // }
        
        // GUILayout.Space(10);
        // if (keyboard != null && oscillator != null)
        // {
        //     float cvValue = keyboard.GetOutput("CV", 0);
        //     GUILayout.Label(string.Format("Keyboard.CV [{0:F1}] → Oscillator.CV", cvValue));
        // }
        
        // if (keyboard != null && envelope != null)
        // {
        //     float gateValue = keyboard.GetOutput("Gate", 0);
        //     GUILayout.Label(string.Format("Keyboard.Gate [{0:F1}] → Envelope.Gate", gateValue));
        // }
        
        // if (oscillator != null && amplifier != null)
        // {
        //     float audioValue = oscillator.GetOutput("Audio", 0);
        //     GUILayout.Label(string.Format("Oscillator.Audio [{0:F3}] → Amplifier.Audio", audioValue));
        // }
        
        // if (envelope != null && amplifier != null)
        // {
        //     float envValue = envelope.GetOutput("CV", 0);
        //     GUILayout.Label(string.Format("Envelope.CV [{0:F3}] → Amplifier.CV", envValue));
        // }
        
        // if (amplifier != null && mainOutput != null)
        // {
        //     float finalAudio = amplifier.GetOutput("Audio", 0);
        //     GUILayout.Label(string.Format("Amplifier.Audio [{0:F3}] → Output.Audio", finalAudio));
        // }
        
        GUILayout.EndArea();
    }
}