using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.State;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class OutputJackView : MonoBehaviour
{
    public SynthModule fromModule;

    
    [SerializeField] private XRBaseInteractable interactable;
    [SerializeField] private XRInteractableAffordanceStateProvider affordanceStateProvider;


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

    //private void OnEnable()
    //{
    //    interactable.selectEntered.AddListener(OnSelectEntered);
    //    interactable.selectExited.AddListener(OnSelectExited);
    //}

    //private void OnDisable()
    //{
    //    interactable.selectEntered.RemoveListener(OnSelectEntered);
    //    interactable.selectExited.RemoveListener(OnSelectExited);
    //}

    //public void OnSelectEntered(SelectEnterEventArgs args)
    //{
    //    // Disable affordances when socket selects
    //    if (args.interactorObject is XRSocketInteractor)
    //    {
    //        affordanceStateProvider.enabled = false;
    //    }
    //}

    //public void OnSelectExited(SelectExitEventArgs args)
    //{
    //    // Re-enable affordances when socket releases
    //    if (args.interactorObject is XRSocketInteractor)
    //    {
    //        affordanceStateProvider.enabled = true;
    //    }
    //}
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
