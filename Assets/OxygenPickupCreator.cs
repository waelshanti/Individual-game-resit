using UnityEngine;

public class OxygenPickupCreator : MonoBehaviour
{
    [ContextMenu("Create Oxygen Pickup")]
    public void CreateOxygenPickup()
    {
        // Create the main oxygen pickup object
        GameObject oxygenPickup = new GameObject("Oxygen Pickup");
        
        // Add a sphere for the main body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = "Body";
        body.transform.SetParent(oxygenPickup.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = Vector3.one * 0.5f;
        
        // Set material to cyan/blue to represent oxygen
        Renderer bodyRenderer = body.GetComponent<Renderer>();
        if (bodyRenderer != null)
        {
            Material oxygenMaterial = new Material(Shader.Find("Standard"));
            oxygenMaterial.color = new Color(0.2f, 0.8f, 1f, 0.8f); // Cyan with transparency
            oxygenMaterial.SetFloat("_Mode", 3); // Transparent mode
            oxygenMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            oxygenMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            oxygenMaterial.SetInt("_ZWrite", 0);
            oxygenMaterial.DisableKeyword("_ALPHATEST_ON");
            oxygenMaterial.EnableKeyword("_ALPHABLEND_ON");
            oxygenMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            oxygenMaterial.renderQueue = 3000;
            bodyRenderer.material = oxygenMaterial;
        }
        
        // Add a smaller sphere inside to represent the oxygen core
        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "Core";
        core.transform.SetParent(oxygenPickup.transform);
        core.transform.localPosition = Vector3.zero;
        core.transform.localScale = Vector3.one * 0.3f;
        
        // Set core material to bright cyan
        Renderer coreRenderer = core.GetComponent<Renderer>();
        if (coreRenderer != null)
        {
            Material coreMaterial = new Material(Shader.Find("Standard"));
            coreMaterial.color = new Color(0.5f, 1f, 1f, 1f); // Bright cyan
            coreMaterial.EnableKeyword("_EMISSION");
            coreMaterial.SetColor("_EmissionColor", new Color(0.2f, 0.8f, 1f, 1f) * 0.5f);
            coreRenderer.material = coreMaterial;
        }
        
        // Add a trigger collider
        SphereCollider triggerCollider = oxygenPickup.AddComponent<SphereCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.radius = 0.8f;
        
        // Add the OxygenPickup script
        OxygenPickup oxygenPickupScript = oxygenPickup.AddComponent<OxygenPickup>();
        oxygenPickupScript.oxygenAmount = 25;
        oxygenPickupScript.destroyOnPickup = true;
        oxygenPickupScript.rotateInPlace = true;
        oxygenPickupScript.rotationSpeed = 90f;
        oxygenPickupScript.bobUpAndDown = true;
        oxygenPickupScript.bobSpeed = 2f;
        oxygenPickupScript.bobHeight = 0.3f;
        
        // Position the pickup in the scene
        oxygenPickup.transform.position = transform.position + Vector3.up * 2f;
        
        Debug.Log("Oxygen Pickup created successfully!");
    }
}
