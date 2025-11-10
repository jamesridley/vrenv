using UnityEngine;
using UnityEngine.UI;

public class ModuleDebugInfoView : MonoBehaviour
{
    public SynthModule module;
    public Canvas canvas;

    public Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // canvas.worldCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (module != null && text != null)
        {
            text.text = module.DebugString();
        }
    }
}
