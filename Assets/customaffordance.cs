using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.State;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class NonSocketAffordanceStateProvider : XRInteractableAffordanceStateProvider
{
    protected override void OnFirstSelectEntered(SelectEnterEventArgs args)
    {
        // Don't trigger affordance if selected by socket
        if (args.interactorObject is XRSocketInteractor)
            return;

        base.OnFirstSelectEntered(args);
    }

    protected override void OnLastSelectExited(SelectExitEventArgs args)
    {
        // Don't trigger affordance if exited from socket
        if (args.interactorObject is XRSocketInteractor)
            return;

        base.OnLastSelectExited(args);
    }

    private void Update()
    {
        
    }
}