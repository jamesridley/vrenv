using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class RimPowerAffordance : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable interactable;
    [SerializeField] private Renderer targetRenderer;

    [SerializeField] private float idlePower = 0f;
    [SerializeField] private float hoverPower = 0.5f;
    [SerializeField] private float selectPower = 1f;
    [SerializeField] private float transitionSpeed = 10f;
    [SerializeField] private bool ignoreSocket = true;
    public Color hoverColor;

    private Material material;
    private float targetPower;
    private float currentPower;
    private Color targetColor;
    private bool isSocketSelected;
    private Color currentColor;
    void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEnter);
        interactable.hoverExited.RemoveListener(OnHoverExit);
    }

    void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (args.interactorObject is not XRSocketInteractor)
        {
            targetColor = hoverColor;
            targetPower = hoverPower;
        }
        targetRenderer.material.SetColor("_RimColor", targetColor);
        targetRenderer.material.SetFloat("_RimPower", targetPower);
    }

    void OnHoverExit(HoverExitEventArgs args)
    {
        targetPower = idlePower;
        targetColor = Color.white;
        targetRenderer.material.SetColor("_RimColor", targetColor);
        targetRenderer.material.SetFloat("_RimPower", targetPower);
    }

    void Update()
    {
        

        
    }
}