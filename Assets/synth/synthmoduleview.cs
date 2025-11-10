using System.Collections.Generic;
using UnityEngine;

public class SynthModuleView : MonoBehaviour
{
    public SynthModule module;

    public List<InputPortView> inputPorts = new List<InputPortView>();
    public List<OutputPortView> outputPorts = new List<OutputPortView>();

    void Start()
    {
        if (module != null)
        {
            module.SetupJacksNow();
            SetupPortViews();
        }
    }

    void SetupPortViews()
    {
        // assert number of port views matches module
        Debug.Assert(inputPorts.Count == module.GetInputs().Count);
        Debug.Assert(outputPorts.Count == module.GetOutputs().Count);



    }
}
