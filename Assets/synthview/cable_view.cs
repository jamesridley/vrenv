using System.Collections;
using GogoGaga.OptimizedRopesAndCables;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public enum CableColor
    {
        Red,
        Blue,
        Green,
        Yellow,
        White,
        Black
    }
public class CableView : MonoBehaviour
{
    public XRSocketInteractor baseSocket;
    public XRGrabInteractable outputJack;

    public XRInteractionManager im;

    public SynthModule fromModule;

    public float snapDuration = 0.5f;
    public float snapDelay = 0.2f;

    public UnityEvent CablePluggedIn;
    public UnityEvent CableUnplugged;

    public Text labelText;

    // private CableColor _cableColor = CableColor.Red;
    public CableColor cableColor = CableColor.Red;
    // private bool isSnapping = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    void Start()
    {
        // foreach (var renderer in GetComponentsInChildren<MeshRenderer>())
        // {
        //     SetColor(renderer, cableColor);
        // }
    }

    public void OnOutputJackPluggedIn(GameObject socket)
    {
        // get xr socket component object 
        CablePluggedIn.Invoke();
    }

    public void OnOutputJackUnplugged()
    {
        CableUnplugged.Invoke();
    }

    public void OnOutputJackDropped(SelectExitEventArgs args)
    {
        Debug.Log("Output jack dropped");

        if (!(args.interactorObject is XRSocketInteractor) && !outputJack.isSelected)
        {
            Debug.Log("Starting snap coroutine to snap cable to output jack");
            StartCoroutine(SnapToOutputJack());
        }
        else
        {
            Debug.Log("Output jack dropped into socket, not snapping");
        }
    }

    private IEnumerator SnapToOutputJack()
    {
        // isSnapping = true;
        Debug.Log("Waiting to snap cable to output jack...");
        yield return new WaitForSeconds(snapDelay);
        // baseSocket.StartManualInteraction((IXRSelectInteractable)outputJack);
        Debug.Log("Snapping cable to output jack");
        if (outputJack.isSelected)
        {
            Debug.Log("Output jack is already selected, aborting snap");
            // isSnapping = false;
            yield break;
        }
        // yield return new WaitForEndOfFrame();

        // Force selection through the interaction manager
        baseSocket.interactionManager.SelectEnter(
            (IXRSelectInteractor)baseSocket,
            (IXRSelectInteractable)outputJack
        );
        // isSnapping = false;
    }

    public void OnOutputJackPickedUp()
    {
        // baseSocket.EndManualInteraction();
    }

    // debug with key press
    private void OnKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("key press detected, snapping cable to output jack");
            StartCoroutine(SnapToOutputJack());
        }
    }

    // Update is called once per frame
    void Update()
    {
        var cable = GetComponent<Rope>();
        cable.ropeLength = Vector3.Distance(baseSocket.transform.position, outputJack.transform.position) * 1.5f;
    }
}
