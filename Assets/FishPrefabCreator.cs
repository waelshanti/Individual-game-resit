using UnityEngine;

public class FishPrefabCreator : MonoBehaviour
{
    [Header("Fish Creation Settings")]
    public bool createFishOnStart = false;
    public Color fishBodyColor = new Color(0.8f, 0.2f, 0.2f); // Dark red
    public Color fishEyeColor = Color.white;
    public Color fishSpikeColor = Color.yellow;
    
    void Start()
    {
        if (createFishOnStart)
        {
            CreateFishPrefab();
        }
    }
    
    [ContextMenu("Create Fish Prefab")]
    public void CreateFishPrefab()
    {
        // Create the main fish body
        GameObject fishBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fishBody.name = "FishBody";
        fishBody.transform.SetParent(transform);
        fishBody.transform.localPosition = Vector3.zero;
        fishBody.transform.localScale = new Vector3(1f, 0.5f, 2f);
        
        // Set fish body color
        Renderer bodyRenderer = fishBody.GetComponent<Renderer>();
        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = fishBodyColor;
        }
        
        // Remove the default collider from body
        DestroyImmediate(fishBody.GetComponent<Collider>());
        
        // Create fish eyes
        GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leftEye.name = "LeftEye";
        leftEye.transform.SetParent(fishBody.transform);
        leftEye.transform.localPosition = new Vector3(-0.3f, 0.1f, 0.5f);
        leftEye.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
        
        Renderer leftEyeRenderer = leftEye.GetComponent<Renderer>();
        if (leftEyeRenderer != null)
        {
            leftEyeRenderer.material.color = fishEyeColor;
        }
        DestroyImmediate(leftEye.GetComponent<Collider>());
        
        GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rightEye.name = "RightEye";
        rightEye.transform.SetParent(fishBody.transform);
        rightEye.transform.localPosition = new Vector3(0.3f, 0.1f, 0.5f);
        rightEye.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
        
        Renderer rightEyeRenderer = rightEye.GetComponent<Renderer>();
        if (rightEyeRenderer != null)
        {
            rightEyeRenderer.material.color = fishEyeColor;
        }
        DestroyImmediate(rightEye.GetComponent<Collider>());
        
        // Create fish spikes (dorsal fin)
        GameObject dorsalFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dorsalFin.name = "DorsalFin";
        dorsalFin.transform.SetParent(fishBody.transform);
        dorsalFin.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        dorsalFin.transform.localScale = new Vector3(0.1f, 0.8f, 0.1f);
        
        Renderer dorsalFinRenderer = dorsalFin.GetComponent<Renderer>();
        if (dorsalFinRenderer != null)
        {
            dorsalFinRenderer.material.color = fishSpikeColor;
        }
        DestroyImmediate(dorsalFin.GetComponent<Collider>());
        
        // Create side spikes
        GameObject leftSpike = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftSpike.name = "LeftSpike";
        leftSpike.transform.SetParent(fishBody.transform);
        leftSpike.transform.localPosition = new Vector3(-0.4f, 0f, 0f);
        leftSpike.transform.localScale = new Vector3(0.1f, 0.6f, 0.1f);
        leftSpike.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        
        Renderer leftSpikeRenderer = leftSpike.GetComponent<Renderer>();
        if (leftSpikeRenderer != null)
        {
            leftSpikeRenderer.material.color = fishSpikeColor;
        }
        DestroyImmediate(leftSpike.GetComponent<Collider>());
        
        GameObject rightSpike = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightSpike.name = "RightSpike";
        rightSpike.transform.SetParent(fishBody.transform);
        rightSpike.transform.localPosition = new Vector3(0.4f, 0f, 0f);
        rightSpike.transform.localScale = new Vector3(0.1f, 0.6f, 0.1f);
        rightSpike.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
        
        Renderer rightSpikeRenderer = rightSpike.GetComponent<Renderer>();
        if (rightSpikeRenderer != null)
        {
            rightSpikeRenderer.material.color = fishSpikeColor;
        }
        DestroyImmediate(rightSpike.GetComponent<Collider>());
        
        // Add trigger collider to the main fish object
        BoxCollider triggerCollider = gameObject.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(1.2f, 1f, 2.2f);
        
        // Add FishTrap component
        FishTrap fishTrapComponent = gameObject.GetComponent<FishTrap>();
        if (fishTrapComponent == null)
        {
            fishTrapComponent = gameObject.AddComponent<FishTrap>();
        }
        
        Debug.Log("FishPrefabCreator: Created fish prefab with all components");
    }
    
    [ContextMenu("Clear Fish")]
    public void ClearFish()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
        
        // Remove components
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            DestroyImmediate(col);
        }
        
        FishTrap fishTrap = GetComponent<FishTrap>();
        if (fishTrap != null)
        {
            DestroyImmediate(fishTrap);
        }
        
        Debug.Log("FishPrefabCreator: Cleared fish");
    }
}
