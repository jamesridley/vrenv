using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public abstract class SynthModule : MonoBehaviour
{
    [SerializeField]
    protected Dictionary<string, ModuleJack> inputs = new Dictionary<string, ModuleJack>();
    protected Dictionary<string, ModuleJack> outputs = new Dictionary<string, ModuleJack>();
    protected Dictionary<string, float> outputValues = new Dictionary<string, float>();
    
    protected float sampleRate;

    // Registry of modules to help cleanup references when a module is destroyed
    private static List<SynthModule> all_modules = new List<SynthModule>();

    // Keep track of XRSocketInteractors we subscribe to so we can remove listeners
    protected List<XRSocketInteractor> inputInteractors = new List<XRSocketInteractor>();

    // Enable runtime snapshot logging for this module when cables are plugged/unplugged.
    // Turn on only for debugging to avoid log spam.
    public bool enable_graph_snapshot_on_patch = true;

    public string id;

    
    
    protected virtual void Start()
    {
        sampleRate = AudioSettings.outputSampleRate;
        SetupJacks();
    }

     protected virtual void Awake()
    {
        id = gameObject.GetInstanceID().ToString();
        if (sampleRate == 0)
            sampleRate = AudioSettings.outputSampleRate;
        // SetupJacks();
        // register for cleanup
        if (!all_modules.Contains(this))
            all_modules.Add(this);
    }
    
    // Public method to ensure jacks are set up immediately
    public void SetupJacksNow()
    {
        if (inputs.Count == 0 && outputs.Count == 0)
        {
            sampleRate = AudioSettings.outputSampleRate;
            SetupJacks();
        }
    }

    public Dictionary<string, ModuleJack> GetInputs() => inputs;
    public Dictionary<string, ModuleJack> GetOutputs() => outputs;

    public void Collect(Dictionary<string, SynthModule> moduleDict)
    {
        foreach (var input in inputs.Values)
        {
            foreach (var conn in input.connections)
            {
                if (!moduleDict.ContainsKey(conn.owner.id))
                {
                    moduleDict[conn.owner.id] = conn.owner;
                    conn.owner.Collect(moduleDict);
                }
            }
        }
    }

    public void SetupOutputGameObject(CableView cableViewGO, string outputName)
    {
        cableViewGO.fromModule = this;
        cableViewGO.outputJack.name = outputName;
        // cableViewGO.outputJack.fromModule = this;
        cableViewGO.outputJack.GetComponent<OutputJackView>().jackName = outputName;
        cableViewGO.outputJack.GetComponent<OutputJackView>().fromModule = this;
    }
    
    public void SetupInputGameObject(XRSocketInteractor inputJackGo, string inputName)
    {
        inputJackGo.name = inputName;
        if (inputJackGo != null)
        {
            inputJackGo.selectEntered.AddListener(this.OnCablePluggedIn);
            inputJackGo.selectExited.AddListener(this.OnCableUnplugged);
            // remember it so we can unsubscribe on destroy
            if (!inputInteractors.Contains(inputJackGo))
                inputInteractors.Add(inputJackGo);

            // find text in children and set to inputName
            var text = inputJackGo.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.text = inputName;
            }
        }
    }

    // Cleanup listeners and remove references to this module from other modules to avoid
    // lingering managed references (a common source of memory leaks in Unity projects)
    protected virtual void OnDestroy()
    {
        // remove UnityEvent listeners we added
        foreach (var inter in inputInteractors)
        {
            if (inter == null) continue;
            inter.selectEntered.RemoveListener(this.OnCablePluggedIn);
            inter.selectExited.RemoveListener(this.OnCableUnplugged);
        }

        // remove any ModuleJack connections in other modules that reference this module
        foreach (var m in all_modules)
        {
            if (m == null || m == this) continue;
            foreach (var input in m.inputs.Values)
            {
                input.connections.RemoveAll(c => c != null && c.owner == this);
            }
        }

        // unregister
        all_modules.Remove(this);
    }
    
    // Override this to define module's inputs and outputs
    protected abstract void SetupJacks();
    
    // Process audio and update all outputs
    public abstract void ProcessAudio(float deltaTime);
    
    // Get output value by name
    public float GetOutput(string outputName, float deltaTime)
    {
        // ProcessAudio(deltaTime);

        if (!outputValues.ContainsKey(outputName)) {
            Debug.LogWarning($"Output '{outputName}' not found in module '{name}'");
        }
        return outputValues.ContainsKey(outputName) ? outputValues[outputName] : 0f;
    }
    
    // Get input signal by name
    protected float GetInput(string inputName, float deltaTime)
    {
        if (inputs.ContainsKey(inputName))
            return inputs[inputName].GetSignal(deltaTime);
        return 0f;
    }
    
    // Helper to create input/output jacks
    protected void AddInput(string name)
    {
        inputs[name] = new ModuleJack(name, this);
    }
    
    protected void AddOutput(string name)
    {
        outputs[name] = new ModuleJack(name, this);
        outputValues[name] = 0f;
    }
    
    // Get jack references for patching
    public ModuleJack GetInputJack(string name) => inputs.ContainsKey(name) ? inputs[name] : null;
    public ModuleJack GetOutputJack(string name) => outputs.ContainsKey(name) ? outputs[name] : null;

    public void PatchInput(SynthModule fromModule, string fromJack, string toJack)
    {
        var outputJack = fromModule.GetOutputJack(fromJack);
        var inputJack = GetInputJack(toJack);

        if (outputJack != null && inputJack != null)
        {
            inputJack.ConnectTo(outputJack);
            Debug.Log($"Patched: {fromModule.name}.{fromJack} → {name}.{toJack}");
        }
        else
        {
            Debug.LogError($"Failed to patch: {fromModule.name}.{fromJack} → {name}.{toJack} (out={outputJack != null}, in={inputJack != null})");
        }
    }

    public void UnpatchInput(SynthModule fromModule, string fromJack, string toJack)
    {
        var outputJack = fromModule.GetOutputJack(fromJack);
        var inputJack = GetInputJack(toJack);

        if (outputJack != null && inputJack != null)
        {
            inputJack.Disconnect(outputJack);
        }
    }

    public void OnCablePluggedIn(SelectEnterEventArgs args)
    {
        Debug.Log("OnCablePluggedIn called");
        Debug.Log("Interactor Object: " + args.interactorObject + " child of " + args.interactorObject.transform.parent.name);
        Debug.Log("Interactable Object: " + args.interactableObject);
        var fromModule = args.interactableObject.transform.GetComponent<OutputJackView>()?.fromModule;
        var fromJack = args.interactableObject.transform.GetComponent<OutputJackView>()?.jackName;
        var toJack = args.interactorObject.transform.name;

        if (fromModule != null && fromJack != null)
        {
            Debug.Log($"Cable plugged in: {fromModule.name}.{fromJack}");
            PatchInput(fromModule, fromJack, toJack);
            if (enable_graph_snapshot_on_patch)
            {
                DebugSynthGraph.SnapshotModule(this);
                DebugSynthGraph.SnapshotModule(fromModule);
            }
        }
        else if (fromModule == null)
        {
            Debug.LogWarning("fromModule is null in OnCablePluggedIn");
        }
        else if (fromJack == null)
        {
            Debug.LogWarning("fromJack is null in OnCablePluggedIn");
        }
    }

    public void OnCableUnplugged(SelectExitEventArgs args)
    {
        var fromModule = args.interactableObject.transform.GetComponent<OutputJackView>()?.fromModule;
        var fromJack = args.interactableObject.transform.GetComponent<OutputJackView>()?.jackName;
        var toJack = args.interactorObject.transform.name;

        if (fromModule != null && fromJack != null)
        {
            Debug.Log($"Cable unplugged: {fromModule.name}.{fromJack}");
            UnpatchInput(fromModule, fromJack, toJack);
            if (enable_graph_snapshot_on_patch)
            {
                DebugSynthGraph.SnapshotModule(this);
                DebugSynthGraph.SnapshotModule(fromModule);
            }
        }
    }

    public bool InputConnectionExists(string jackName) {
        if (inputs.ContainsKey(jackName)) {
            return inputs[jackName].connections.Count > 0;
        }
        return false;
    }

    public string DebugString()
    {
        var delta = Time.deltaTime;
        return $"SynthModule: {name} (id={id})\n" +
               $"  Inputs:\n" +
               string.Join("\n", inputs.Values.Select(jack => $"    {jack.name}: connections={jack.connections.Count}\n" +
               string.Join("\n", jack.connections.Select(conn => $"      {conn.owner.name}.{conn.name} [{conn.owner.GetOutput(conn.name, delta):F2}] -> {name}.{jack.name} [{GetInput(jack.name, delta):F2}]")))) + "\n" +
               $"  Outputs:\n" +
               string.Join("\n", outputs.Values.Select(jack => $"    {jack.name}: connections={jack.connections.Count}" +
               string.Join("\n", jack.connections.Select(conn => $"      {name}.{jack.name} [{GetOutput(jack.name, delta):F2}] -> {conn.owner.name}.{conn.name} [{conn.owner.GetInput(conn.name, delta):F2}]")))) + "\nInfo:\n" + GetExtraDebugInfo();
    }

    protected virtual string GetExtraDebugInfo()
    {
        return "";
    }

    void SetColor(MeshRenderer renderer, CableColor color)
    {
        Color c = Color.red;
        switch (color)
        {
            case CableColor.Red:
                c = Color.red;
                break;
            case CableColor.Blue:
                c = Color.blue;
                break;
            case CableColor.Green:
                c = Color.green;
                break;
            case CableColor.Yellow:
                c = Color.yellow;
                break;
            case CableColor.White:
                c = Color.white;
                break;
            case CableColor.Black:
                c = Color.black;
                break;
        }
        renderer.material.color = c;
    }
}