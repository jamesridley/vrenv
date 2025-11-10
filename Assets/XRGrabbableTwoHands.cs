using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class HandSpecificGrab : XRGrabInteractable
{
    [Header("Attach Points")]
    public Transform leftHandAttachPoint;
    public Transform rightHandAttachPoint;
    
    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        // Detect which hand is grabbing
        if (IsLeftHand(args.interactorObject))
        {
            attachTransform = leftHandAttachPoint;
        }
        else
        {
            attachTransform = rightHandAttachPoint;
        }
        
        base.OnSelectEntering(args);
    }
    
    private bool IsLeftHand(IXRSelectInteractor interactor)
    {
        // Method 1: Check by GameObject name
        if (interactor.transform.name.Contains("Left"))
            return true;
        
        // Method 2: Check by tag (if you've tagged your controllers)
        if (interactor.transform.CompareTag("LeftHand"))
            return true;
            
        return false;
    }
}