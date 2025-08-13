using UnityEngine;
using UnityEngine.Rendering;

public class UnderwaterFog : MonoBehaviour
{
    [Header("Fog Settings")]
    public bool enableFog = true;
    public Color fogColor = new Color(0.1f, 0.3f, 0.5f, 1f); // Deep blue
    public float fogDensity = 0.02f;
    public float fogStartDistance = 5f;
    public float fogEndDistance = 50f;
    public float murkinessMultiplier = 1f; // Increase for more murky water
    
    [Header("Underwater Effects")]
    public bool enableUnderwaterDistortion = true;
    public float distortionStrength = 0.1f;
    public float distortionSpeed = 1f;
    public Color underwaterTint = new Color(0.2f, 0.4f, 0.6f, 0.3f);
    public bool preserveExistingSkybox = true;
    
    [Header("Particle Effects")]
    public bool enableParticleFog = true;
    public GameObject fogParticlePrefab;
    public int particleCount = 100;
    public float particleSpeed = 0.5f;
    public float particleSize = 0.1f;
    
    [Header("Audio Effects")]
    public bool enableUnderwaterAudio = true;
    public AudioClip underwaterAmbience;
    public float audioVolume = 0.3f;
    
    private Camera mainCamera;
    private AudioSource audioSource;
    private ParticleSystem fogParticles;
    private Material originalSkybox;
    private bool fogWasEnabled;
    
    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        // Store original fog settings
        fogWasEnabled = RenderSettings.fog;
        
        // Setup underwater fog
        SetupUnderwaterFog();
        
        // Setup particle effects
        if (enableParticleFog)
        {
            SetupParticleFog();
        }
        
        // Setup audio
        if (enableUnderwaterAudio)
        {
            SetupUnderwaterAudio();
        }
        
        Debug.Log("Underwater fog system initialized");
    }
    
    void SetupUnderwaterFog()
    {
        if (!enableFog) return;
        
        // Enable fog
        RenderSettings.fog = true;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = fogDensity;
        
        // Set fog distances
        RenderSettings.fogStartDistance = fogStartDistance;
        RenderSettings.fogEndDistance = fogEndDistance;
        
        // Store original skybox
        originalSkybox = RenderSettings.skybox;
        
        // Only create underwater skybox if not preserving existing one
        if (!preserveExistingSkybox)
        {
            CreateUnderwaterSkybox();
        }
        else
        {
            Debug.Log("Preserving existing skybox - underwater fog will work with your custom skybox");
        }
        
        Debug.Log($"Underwater fog enabled - Color: {fogColor}, Density: {fogDensity}");
    }
    
    void CreateUnderwaterSkybox()
    {
        // Create a simple underwater skybox material
        Material underwaterSkybox = new Material(Shader.Find("Skybox/Procedural"));
        underwaterSkybox.SetColor("_SkyTint", underwaterTint);
        underwaterSkybox.SetFloat("_Exposure", 0.5f);
        underwaterSkybox.SetFloat("_SunSize", 0.1f);
        underwaterSkybox.SetFloat("_AtmosphereThickness", 0.5f);
        
        RenderSettings.skybox = underwaterSkybox;
    }
    
    void SetupParticleFog()
    {
        // Create particle system for floating particles
        GameObject particleGO = new GameObject("UnderwaterParticles");
        particleGO.transform.SetParent(transform);
        
        fogParticles = particleGO.AddComponent<ParticleSystem>();
        var main = fogParticles.main;
        main.startLifetime = 10f;
        main.startSpeed = particleSpeed;
        main.startSize = particleSize;
        main.startColor = new Color(0.8f, 0.9f, 1f, 0.3f);
        main.maxParticles = particleCount;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        
        var emission = fogParticles.emission;
        emission.rateOverTime = particleCount / 10f;
        
        var shape = fogParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(50f, 20f, 50f);
        
        var velocityOverLifetime = fogParticles.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
        velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);
        velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);
        velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);
        
        var sizeOverLifetime = fogParticles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        
        var colorOverLifetime = fogParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(
            new Color(0.8f, 0.9f, 1f, 0.1f),
            new Color(0.8f, 0.9f, 1f, 0.5f)
        );
        
        Debug.Log("Underwater particle fog created");
    }
    
    void SetupUnderwaterAudio()
    {
        if (underwaterAmbience == null) return;
        
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = underwaterAmbience;
        audioSource.volume = audioVolume;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f; // 2D sound
        audioSource.Play();
        
        Debug.Log("Underwater audio enabled");
    }
    
    void Update()
    {
        // Update fog based on camera position
        if (mainCamera != null && enableFog)
        {
            UpdateFogBasedOnDepth();
        }
        
        // Update particle system position to follow camera
        if (fogParticles != null && mainCamera != null)
        {
            fogParticles.transform.position = mainCamera.transform.position;
        }
    }
    
    void UpdateFogBasedOnDepth()
    {
        // Adjust fog density based on camera depth
        float cameraDepth = Mathf.Abs(mainCamera.transform.position.y);
        float depthMultiplier = Mathf.Clamp01(cameraDepth / 20f);
        
        // Increase fog density at greater depths with murkiness multiplier
        float adjustedDensity = fogDensity * murkinessMultiplier * (1f + depthMultiplier * 2f);
        RenderSettings.fogDensity = adjustedDensity;
        
        // Adjust fog color based on depth (darker at greater depths)
        Color depthColor = Color.Lerp(fogColor, Color.black, depthMultiplier * 0.5f);
        RenderSettings.fogColor = depthColor;
    }
    
    void OnDestroy()
    {
        // Restore original fog settings
        RenderSettings.fog = fogWasEnabled;
        
        // Only restore skybox if we changed it
        if (!preserveExistingSkybox)
        {
            RenderSettings.skybox = originalSkybox;
        }
        
        Debug.Log("Underwater fog system cleaned up");
    }
    
    [ContextMenu("Toggle Fog")]
    public void ToggleFog()
    {
        enableFog = !enableFog;
        RenderSettings.fog = enableFog;
        Debug.Log($"Underwater fog {(enableFog ? "enabled" : "disabled")}");
    }
    
    [ContextMenu("Increase Fog Density")]
    public void IncreaseFogDensity()
    {
        fogDensity += 0.01f;
        RenderSettings.fogDensity = fogDensity;
        Debug.Log($"Fog density increased to {fogDensity}");
    }
    
    [ContextMenu("Decrease Fog Density")]
    public void DecreaseFogDensity()
    {
        fogDensity = Mathf.Max(0f, fogDensity - 0.01f);
        RenderSettings.fogDensity = fogDensity;
        Debug.Log($"Fog density decreased to {fogDensity}");
    }
    
    [ContextMenu("Increase Murkiness")]
    public void IncreaseMurkiness()
    {
        murkinessMultiplier += 0.5f;
        Debug.Log($"Murkiness increased to {murkinessMultiplier}");
    }
    
    [ContextMenu("Decrease Murkiness")]
    public void DecreaseMurkiness()
    {
        murkinessMultiplier = Mathf.Max(0.1f, murkinessMultiplier - 0.5f);
        Debug.Log($"Murkiness decreased to {murkinessMultiplier}");
    }
    
    [ContextMenu("Set Very Murky")]
    public void SetVeryMurky()
    {
        fogDensity = 0.05f;
        murkinessMultiplier = 3f;
        fogColor = new Color(0.05f, 0.15f, 0.25f, 1f); // Darker blue
        Debug.Log("Set to very murky water settings");
    }
    
    [ContextMenu("Set Slightly Murky")]
    public void SetSlightlyMurky()
    {
        fogDensity = 0.03f;
        murkinessMultiplier = 1.5f;
        fogColor = new Color(0.15f, 0.25f, 0.4f, 1f); // Medium blue
        Debug.Log("Set to slightly murky water settings");
    }
    
    public void SetFogColor(Color newColor)
    {
        fogColor = newColor;
        RenderSettings.fogColor = fogColor;
        Debug.Log($"Fog color changed to {newColor}");
    }
}
