using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class KnobTransformer : XRBaseGrabTransformer
{
    [Header("Knob Settings")]
    [SerializeField] private float minAngle = -150f;
    [SerializeField] private float maxAngle = 150f;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    
    [Header("Value Output")]
    [Range(0f, 1f)]
    [SerializeField] private float currentValue = 0.5f;
    [SerializeField] private bool snapToSteps = false;
    [SerializeField] private int numberOfSteps = 10;
    
    [Header("Events")]
    public UnityEvent<float> onValueChanged;
    
    private float targetAngle;
    private Vector3 initialHandDirection;
    private float grabStartAngle;
    
    public override void OnGrab(XRGrabInteractable grabInteractable)
    {
        base.OnGrab(grabInteractable);
        
        // Set initial angle from current value
        targetAngle = Mathf.Lerp(minAngle, maxAngle, currentValue);
        grabStartAngle = targetAngle;
    }
    
    public override void OnGrabCountChanged(XRGrabInteractable grabInteractable, 
        Pose targetPose, Vector3 localScale)
    {
        base.OnGrabCountChanged(grabInteractable, targetPose, localScale);
        
        if (grabInteractable.interactorsSelecting.Count > 0)
        {
            var interactor = grabInteractable.interactorsSelecting[0];
            Vector3 toHand = interactor.transform.position - grabInteractable.transform.position;
            initialHandDirection = Vector3.ProjectOnPlane(toHand, rotationAxis).normalized;
            grabStartAngle = targetAngle;
        }
    }
    
    public override void Process(XRGrabInteractable grabInteractable, 
        XRInteractionUpdateOrder.UpdatePhase updatePhase, 
        ref Pose targetPose, 
        ref Vector3 localScale)
    {
        if (grabInteractable.interactorsSelecting.Count > 0)
        {
            var interactor = grabInteractable.interactorsSelecting[0];
            Vector3 toHand = interactor.transform.position - grabInteractable.transform.position;
            Vector3 currentHandDirection = Vector3.ProjectOnPlane(toHand, rotationAxis).normalized;
            
            // Calculate rotation delta
            float angleDelta = Vector3.SignedAngle(initialHandDirection, currentHandDirection, rotationAxis);
            targetAngle = Mathf.Clamp(grabStartAngle + angleDelta, minAngle, maxAngle);
            
            // Calculate normalized value
            float normalizedValue = Mathf.InverseLerp(minAngle, maxAngle, targetAngle);
            
            // Apply stepping
            if (snapToSteps && numberOfSteps > 1)
            {
                float step = 1f / (numberOfSteps - 1);
                normalizedValue = Mathf.Round(normalizedValue / step) * step;
                targetAngle = Mathf.Lerp(minAngle, maxAngle, normalizedValue);
            }
            
            // Update value
            if (!Mathf.Approximately(currentValue, normalizedValue))
            {
                currentValue = normalizedValue;
                onValueChanged?.Invoke(currentValue);
            }
        }
        
        // Apply rotation - lock other axes
        Vector3 euler = targetPose.rotation.eulerAngles;
        if (rotationAxis.y > 0) euler = new Vector3(0, targetAngle, 0);
        else if (rotationAxis.x > 0) euler = new Vector3(targetAngle, 0, 0);
        else euler = new Vector3(0, 0, targetAngle);

        Vector3 initialRotation = grabInteractable.transform.rotation.eulerAngles;
        euler = euler - initialRotation;
        
        targetPose.rotation = Quaternion.Euler(euler);
    }
    
    public void SetValue(float value)
    {
        currentValue = Mathf.Clamp01(value);
        targetAngle = Mathf.Lerp(minAngle, maxAngle, currentValue);
    }
    
    public float GetValue() => currentValue;
}
