using UnityEngine;
using UnityEngine.Rendering;

public class Scope : MonoBehaviour
{
    [Header("Texture Settings")]
    public int textureWidth = 512;
    public int textureHeight = 512;
    
    [Header("Line Settings")]
    public Material lineMaterial;
    public float lineWidth = 0.1f;
    public Color lineColor = Color.white;
    
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public int audioSampleCount = 512;
    public float audioScale = 3f;
    
    [Header("Target Mesh")]
    public MeshRenderer targetMesh;
    
    private RenderTexture renderTexture;
    private Camera renderCamera;
    private LineRenderer lineRenderer;
    private GameObject lineObject;
    private int lineLayer;
    private float[] audioData;
    
    void Start()
    {
        SetupRenderTexture();
        SetupRenderCamera();
        SetupLineRenderer();
        ApplyTextureToMesh();
        
        // Initial render
        RenderLine();
    }
    
    void SetupRenderTexture()
    {
        renderTexture = new RenderTexture(textureWidth, textureHeight, 24);
        renderTexture.Create();
    }
    public Material lineExtraMaterial;
    void SetupRenderCamera()
    {
        
        // Create a camera specifically for rendering the line to texture
        GameObject cameraObj = new GameObject("Line Render Camera");
        renderCamera = cameraObj.AddComponent<Camera>();

        
        // Position camera to look at the drawing area
        renderCamera.transform.position = new Vector3(0, 0, -10);
        renderCamera.transform.rotation = Quaternion.identity;

        
        
        // Configure camera for orthographic rendering
        renderCamera.orthographic = true;
        renderCamera.orthographicSize = 5f;
        renderCamera.nearClipPlane = 0.1f;
        renderCamera.farClipPlane = 20f;
        
        // Set the render texture as target
        renderCamera.targetTexture = renderTexture;
        
        // Clear with transparent background
        renderCamera.clearFlags = CameraClearFlags.SolidColor;
        renderCamera.backgroundColor = Color.clear;
        
        // Try to use LineTexture layer, fallback to creating a high layer number
        int lineLayer = LayerMask.NameToLayer("LineTexture");
        if (lineLayer == -1)
        {
            // Use layer 31 as fallback (usually unused)
            lineLayer = 31;
        }

        // enable motion blur
        
        
        // Only render the specified layer
        renderCamera.cullingMask = 1 << lineLayer;
        
        // Store the layer for use when creating the line
        this.lineLayer = lineLayer;
        
        // Disable the render camera by default - we'll only render when needed
        renderCamera.enabled = false;
    }
    
    void SetupLineRenderer()
    {
        // Create line renderer object
        lineObject = new GameObject("Line");
        
        // Set the line object to the dedicated layer
        lineObject.layer = lineLayer;
        
        lineRenderer = lineObject.AddComponent<LineRenderer>();
        
        // Configure line renderer
        lineRenderer.material = lineMaterial;
        lineRenderer.colorGradient.mode = GradientMode.Fixed;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.useWorldSpace = true;
        

        // hide from main camera
        lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lineRenderer.receiveShadows = false;
        
        
        // Set initial line positions (you can modify this)
        DrawSampleLine();
    }
    
    void DrawSampleLine()
    {
        if (audioSource == null) return;
        
        // Initialize audio data array
        audioData = new float[audioSampleCount];
        
        // Set line renderer point count
        lineRenderer.positionCount = audioSampleCount;
        
        // Draw initial line (will be updated in Update())
        UpdateAudioLine();
    }
    
    void UpdateAudioLine()
    {
        if (audioSource == null || audioData == null) return;
        
        // Get audio output data
        audioSource.GetOutputData(audioData, 0);
        
        // Convert audio data to line positions
        for (int i = 0; i < audioSampleCount; i++)
        {
            float t = (float)i / (audioSampleCount - 1);
            float x = Mathf.Lerp(-4f, 4f, t);
            float y = audioData[i] * audioScale;
            
            lineRenderer.SetPosition(i, new Vector3(x, y, 0));
        }
        
        // Render the updated line
        RenderLine();
    }
    
    void Update()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            UpdateAudioLine();
        }
    }
    
    void ApplyTextureToMesh()
    {
        if (targetMesh != null)
        {
            // Create a new material instance to avoid modifying the original
            Material meshMaterial = new Material(targetMesh.material);
            meshMaterial.SetTexture("_MainTex", renderTexture);
            meshMaterial.SetTexture("_EmissionMap", renderTexture);
            meshMaterial.EnableKeyword("_EMISSION");
            meshMaterial.SetColor("_EmissionColor", Color.white);
            meshMaterial.mainTexture = renderTexture;
            targetMesh.material = meshMaterial;
        }
    }
    
    // Call this method to update the line and re-render
    public void UpdateLine(Vector3[] positions)
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = positions.Length;
            lineRenderer.SetPositions(positions);
            
            // Manually render the camera
            RenderLine();
        }
    }
    
    // Alternative method for setting individual positions
    public void SetLinePosition(int index, Vector3 position)
    {
        if (lineRenderer != null && index < lineRenderer.positionCount)
        {
            lineRenderer.SetPosition(index, position);
            RenderLine();
        }
    }
    
    // Method to clear the texture and redraw
    public void ClearAndRedraw()
    {
        RenderLine();
    }
    
    // Private method to handle rendering
    private void RenderLine()
    {
        if (renderCamera != null)
        {
            renderCamera.Render();
        }
    }
    
    void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
        }
    }
}