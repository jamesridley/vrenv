using UnityEngine;
using UnityEngine.UI;

public class OutputJackView : MonoBehaviour
{
    public SynthModule fromModule;

    //set label when name changes
    private string _jackName;
    public string jackName
    {
        get { return _jackName; }
        set
        {
            _jackName = value;
            if (labelText != null)
            {
                labelText.text = _jackName;
            }
        }
    }

    public Text labelText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        jackName = transform.parent.name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
