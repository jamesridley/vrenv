using UnityEngine;

public class InputPortView : MonoBehaviour
{
    public Transform snapPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.AddComponent<SphereCollider>();
        gameObject.GetComponent<SphereCollider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<OutputPortView>() != null)
        {

            Debug.Log("Connected to output port");
            // snap to position
            // other.transform.position = snapPosition.position;
            // other.transform.rotation = snapPosition.rotation * Quaternion.Euler(0, 180, 0);
            other.transform.SetParent(snapPosition);
            // release from drag
            var drag = other.GetComponent<DragAndDrop>();
            if (drag != null)
            {
                drag.EndDrag();
            }
            var incomingcable = other.GetComponentInParent<Cable>();
            if (incomingcable != null)
            {
                Connect(incomingcable);
            }
        }
    }

    

    public void Connect(Cable cable)
    {
        var outputModule = cable.synthModule;
        var inputModule = GetComponentInParent<SynthModule>();
        if (outputModule != null && inputModule != null)
        {
            inputModule.PatchInput( outputModule, cable.name, name);
            Debug.Log("Connected " + outputModule.name + " to " + inputModule.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
