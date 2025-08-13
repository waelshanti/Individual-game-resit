using UnityEngine;

public class SharkPrefabCreator : MonoBehaviour
{
    [Header("Shark Creation Settings")]
    public bool createSharkOnStart = false;
    public Color sharkBodyColor = new Color(0.3f, 0.3f, 0.4f); // Dark blue-gray
    public Color sharkEyeColor = Color.white;
    public Color sharkFinColor = new Color(0.2f, 0.2f, 0.3f); // Darker blue
    public Color sharkTeethColor = Color.white;
    
    void Start()
    {
        if (createSharkOnStart)
        {
            CreateSharkPrefab();
        }
    }
    
    [ContextMenu("Create Shark Prefab")]
    public void CreateSharkPrefab()
    {
        // Create the main shark body
        GameObject sharkBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sharkBody.name = "SharkBody";
        sharkBody.transform.SetParent(transform);
        sharkBody.transform.localPosition = Vector3.zero;
        sharkBody.transform.localScale = new Vector3(2f, 1f, 4f);
        
        // Set shark body color
        Renderer bodyRenderer = sharkBody.GetComponent<Renderer>();
        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = sharkBodyColor;
        }
        
        // Remove the default collider from body
        DestroyImmediate(sharkBody.GetComponent<Collider>());
        
        // Create shark eyes
        GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leftEye.name = "LeftEye";
        leftEye.transform.SetParent(sharkBody.transform);
        leftEye.transform.localPosition = new Vector3(-0.6f, 0.2f, 1f);
        leftEye.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        Renderer leftEyeRenderer = leftEye.GetComponent<Renderer>();
        if (leftEyeRenderer != null)
        {
            leftEyeRenderer.material.color = sharkEyeColor;
        }
        DestroyImmediate(leftEye.GetComponent<Collider>());
        
        GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rightEye.name = "RightEye";
        rightEye.transform.SetParent(sharkBody.transform);
        rightEye.transform.localPosition = new Vector3(0.6f, 0.2f, 1f);
        rightEye.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        Renderer rightEyeRenderer = rightEye.GetComponent<Renderer>();
        if (rightEyeRenderer != null)
        {
            rightEyeRenderer.material.color = sharkEyeColor;
        }
        DestroyImmediate(rightEye.GetComponent<Collider>());
        
        // Create dorsal fin
        GameObject dorsalFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dorsalFin.name = "DorsalFin";
        dorsalFin.transform.SetParent(sharkBody.transform);
        dorsalFin.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        dorsalFin.transform.localScale = new Vector3(0.2f, 1.2f, 0.1f);
        
        Renderer dorsalFinRenderer = dorsalFin.GetComponent<Renderer>();
        if (dorsalFinRenderer != null)
        {
            dorsalFinRenderer.material.color = sharkFinColor;
        }
        DestroyImmediate(dorsalFin.GetComponent<Collider>());
        
        // Create tail fin
        GameObject tailFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tailFin.name = "TailFin";
        tailFin.transform.SetParent(sharkBody.transform);
        tailFin.transform.localPosition = new Vector3(0f, 0f, -1.8f);
        tailFin.transform.localScale = new Vector3(0.1f, 1.5f, 0.8f);
        tailFin.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        
        Renderer tailFinRenderer = tailFin.GetComponent<Renderer>();
        if (tailFinRenderer != null)
        {
            tailFinRenderer.material.color = sharkFinColor;
        }
        DestroyImmediate(tailFin.GetComponent<Collider>());
        
        // Create pectoral fins
        GameObject leftPectoralFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        leftPectoralFin.name = "LeftPectoralFin";
        leftPectoralFin.transform.SetParent(sharkBody.transform);
        leftPectoralFin.transform.localPosition = new Vector3(-1f, 0f, 0f);
        leftPectoralFin.transform.localScale = new Vector3(0.8f, 0.1f, 1.2f);
        leftPectoralFin.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        
        Renderer leftPectoralFinRenderer = leftPectoralFin.GetComponent<Renderer>();
        if (leftPectoralFinRenderer != null)
        {
            leftPectoralFinRenderer.material.color = sharkFinColor;
        }
        DestroyImmediate(leftPectoralFin.GetComponent<Collider>());
        
        GameObject rightPectoralFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rightPectoralFin.name = "RightPectoralFin";
        rightPectoralFin.transform.SetParent(sharkBody.transform);
        rightPectoralFin.transform.localPosition = new Vector3(1f, 0f, 0f);
        rightPectoralFin.transform.localScale = new Vector3(0.8f, 0.1f, 1.2f);
        rightPectoralFin.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
        
        Renderer rightPectoralFinRenderer = rightPectoralFin.GetComponent<Renderer>();
        if (rightPectoralFinRenderer != null)
        {
            rightPectoralFinRenderer.material.color = sharkFinColor;
        }
        DestroyImmediate(rightPectoralFin.GetComponent<Collider>());
        
        // Create shark mouth/teeth
        GameObject sharkMouth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sharkMouth.name = "SharkMouth";
        sharkMouth.transform.SetParent(sharkBody.transform);
        sharkMouth.transform.localPosition = new Vector3(0f, -0.2f, 1.5f);
        sharkMouth.transform.localScale = new Vector3(1.2f, 0.3f, 0.5f);
        
        Renderer sharkMouthRenderer = sharkMouth.GetComponent<Renderer>();
        if (sharkMouthRenderer != null)
        {
            sharkMouthRenderer.material.color = sharkTeethColor;
        }
        DestroyImmediate(sharkMouth.GetComponent<Collider>());
        
        // Create individual teeth
        for (int i = 0; i < 6; i++)
        {
            GameObject tooth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tooth.name = $"Tooth_{i}";
            tooth.transform.SetParent(sharkMouth.transform);
            tooth.transform.localPosition = new Vector3(-0.4f + (i * 0.16f), 0.1f, 0.1f);
            tooth.transform.localScale = new Vector3(0.05f, 0.2f, 0.05f);
            tooth.transform.localRotation = Quaternion.Euler(0f, 0f, 15f);
            
            Renderer toothRenderer = tooth.GetComponent<Renderer>();
            if (toothRenderer != null)
            {
                toothRenderer.material.color = sharkTeethColor;
            }
            DestroyImmediate(tooth.GetComponent<Collider>());
        }
        
        // Add trigger collider to the main shark object
        BoxCollider triggerCollider = gameObject.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(2.5f, 1.5f, 4.5f);
        
        // Add Shark component
        Shark sharkComponent = gameObject.GetComponent<Shark>();
        if (sharkComponent == null)
        {
            sharkComponent = gameObject.AddComponent<Shark>();
        }
        
        Debug.Log("SharkPrefabCreator: Created shark prefab with all components");
    }
    
    [ContextMenu("Clear Shark")]
    public void ClearShark()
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
        
        Shark shark = GetComponent<Shark>();
        if (shark != null)
        {
            DestroyImmediate(shark);
        }
        
        Debug.Log("SharkPrefabCreator: Cleared shark");
    }
}
