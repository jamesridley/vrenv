using Unity.XRContent.Interaction;
using UnityEngine;
using UnityEngine.UI;

public class KnobUI : MonoBehaviour
{
    public XRKnob knob;
    public Slider slider;

    private float mappedMinValue;
    private float mappedMaxValue;

    private RectTransform rectTransform;

    private float mapValue(float rawvalue)
    {
        // map rawvalue (0-1) to knobTransformer min/max
        return mappedMinValue + (mappedMaxValue - mappedMinValue) * rawvalue;
    }

    public void SetValue(float rawvalue)
    {
        // float mappedValue = mapValue(rawvalue);
        float minAngle = knob.MinAngle;
        float maxAngle = knob.MaxAngle;

        // map to 360 degree rotation
        mappedMinValue = 0;
        mappedMaxValue = 2*maxAngle;

        float angleRange = maxAngle - minAngle;
        rectTransform.localRotation = Quaternion.Euler(-90, 0, minAngle);

        // slider.minValue = -mappedMinValue;
        slider.minValue = 0;
        slider.maxValue = 360f;
        slider.value = mapValue(rawvalue);
    }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }
}
